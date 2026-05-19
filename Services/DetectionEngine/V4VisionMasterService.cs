using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services.DetectionEngine.Parsers;

namespace XcmTriple.Services.DetectionEngine;

/// <summary>
/// VisionMaster OCR 检测引擎
/// - 在 Windows + 已安装 VisionMaster SDK 的构建机上，定义 VISIONMASTER_SDK 符号编译
/// - Mac 开发机使用桩实现（所有 VM 类型被条件编译排除）
/// </summary>
public class V4VisionMasterService : IDetectionEngine, IDisposable
{
    private bool _isConnected;
    private Guid _currentTaskId;
    private string _solutionPath = string.Empty;
    private string _procedureName = string.Empty;
    private readonly OcrParserFactory _parserFactory = new();
    private OcrParserType _currentParserType = OcrParserType.SemicolonDelimited;

    public bool IsConnected => _isConnected;
    public string? RtspUrl { get; set; }

    public event Action<DetectionResultDto>? OnResultReceived;
    public event Action<bool>? OnConnectionStateChanged;
    public event Action? OnHeartbeatReceived;
    public event Action? OnHeartbeatLost;
    public event Action? OnReconnecting;
    public event Action? OnReconnected;

    // === 仅 Windows SDK ===
#if VISIONMASTER_SDK
    private VmProcedure? _procedure;
    private bool _isSolutionLoaded;

    public V4VisionMasterService()
    {
        VmSolution.OnWorkStatusEvent += VmSolution_OnWorkStatusEvent;
        VmSolution.OnProcessStatusStartEvent += VmSolution_OnProcessStatusStartEvent;
        VmSolution.OnProcessStatusStopEvent += VmSolution_OnProcessStatusStopEvent;
    }

    private void VmSolution_OnProcessStatusStartEvent(ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO statusInfo)
    {
        if (statusInfo.nStatus == 0)
        {
            _isConnected = true;
            OnConnectionStateChanged?.Invoke(true);
        }
    }

    private void VmSolution_OnProcessStatusStopEvent(ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO statusInfo)
    {
        if (statusInfo.nStopAction == 1)
        {
            _isConnected = false;
            OnConnectionStateChanged?.Invoke(false);
        }
    }

    private void VmSolution_OnWorkStatusEvent(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
    {
        if (workStatusInfo.nWorkStatus == 0 && workStatusInfo.nProcessID == 10000)
        {
            if (_procedure == null) return;

            try
            {
                var ioNameInfos = _procedure.ModuResult.GetAllOutputNameInfo();
                if (ioNameInfos.Count != 0 &&
                    ioNameInfos[0].TypeName == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_STRING)
                {
                    var strResult = _procedure.ModuResult.GetOutputString(ioNameInfos[0].Name).astStringVal[0].strValue;
                    if (strResult != null)
                    {
                        var dto = ParseOcrResult(strResult, _procedure.ProcessTime);
                        OnResultReceived?.Invoke(dto);
                    }
                }
            }
            catch (VmException ex)
            {
                OnResultReceived?.Invoke(new DetectionResultDto
                {
                    Result = DetectionResult.NG,
                    RejectReason = $"VisionMaster错误: 0x{Convert.ToString(ex.errorCode, 16)}",
                    DetectionTime = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                OnResultReceived?.Invoke(new DetectionResultDto
                {
                    Result = DetectionResult.NG,
                    RejectReason = $"OCR异常: {ex.Message}",
                    DetectionTime = DateTime.Now
                });
            }
        }
    }

    public Task<bool> ConnectAsync(string ip, int port)
    {
        _isConnected = true;
        OnConnectionStateChanged?.Invoke(true);
        return Task.FromResult(true);
    }

    public Task DisconnectAsync()
    {
        if (_isSolutionLoaded && _procedure != null)
        {
            try
            {
                _procedure.ContinuousRunEnable = false;
                VmSolution.Save();
            }
            catch { }
            _isSolutionLoaded = false;
        }
        _isConnected = false;
        _procedure = null;
        OnConnectionStateChanged?.Invoke(false);
        return Task.CompletedTask;
    }

    public bool LoadSolution(string solutionPath, string procedureName = "")
    {
        if (_isSolutionLoaded) return true;

        try
        {
            VmSolution.Load(solutionPath);
            _isSolutionLoaded = true;
            _solutionPath = solutionPath;

            var processList = VmSolution.Instance.GetAllProcedureList();
            if (processList.nNum > 0)
            {
                var name = string.IsNullOrEmpty(procedureName)
                    ? processList.astProcessInfo[0].strProcessName
                    : procedureName;
                _procedure = VmSolution.Instance[name] as VmProcedure;
                _procedureName = name;
            }

            return _procedure != null;
        }
        catch (VmException ex)
        {
            System.Diagnostics.Debug.WriteLine($"加载方案失败: 0x{Convert.ToString(ex.errorCode, 16)}");
            return false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"加载方案异常: {ex.Message}");
            return false;
        }
    }

    public void RunOnce()
    {
        if (_isSolutionLoaded && _procedure != null)
            _procedure.Run();
    }

    public void ToggleContinuousRun()
    {
        if (_isSolutionLoaded && _procedure != null)
            _procedure.ContinuousRunEnable = !_procedure.ContinuousRunEnable;
    }

    public void SetContinuousRun(bool enable)
    {
        if (_isSolutionLoaded && _procedure != null)
            _procedure.ContinuousRunEnable = enable;
    }

    public void SetOcrParserType(OcrParserType parserType)
    {
        _currentParserType = parserType;
    }

    private DetectionResultDto ParseOcrResult(string ocrText, int processTimeMs)
    {
        var dto = new DetectionResultDto
        {
            TaskId = _currentTaskId,
            Barcode = $"BAR{DateTime.Now:yyyyMMddHHmmss}",
            DetectionTime = DateTime.Now
        };

        try
        {
            var resultParser = _parserFactory.GetResultParser(_currentParserType);
            var parsedResult = resultParser.Parse(ocrText);

            if (!parsedResult.IsSuccess)
            {
                dto.Result = DetectionResult.NG;
                dto.RejectReason = parsedResult.ErrorMessage;
                return dto;
            }

            dto.Result = DetectionResult.OK;

            var textParser = _parserFactory.GetTextParser(_currentParserType);
            var threePeriod = textParser.Parse(parsedResult.OcrText);

            dto.ProductionDate = threePeriod.ProductionDate;
            dto.ExpiryDate = threePeriod.ExpiryDate;
            dto.BatchNumber = threePeriod.BatchNumber;
        }
        catch (Exception ex)
        {
            dto.Result = DetectionResult.NG;
            dto.RejectReason = $"OCR解析异常: {ex.Message}";
        }

        return dto;
    }

    public void Dispose()
    {
        DisconnectAsync().Wait();
        VmSolution.OnWorkStatusEvent -= VmSolution_OnWorkStatusEvent;
        VmSolution.OnProcessStatusStartEvent -= VmSolution_OnProcessStatusStartEvent;
        VmSolution.OnProcessStatusStopEvent -= VmSolution_OnProcessStatusStopEvent;
        GC.SuppressFinalize(this);
    }
#else
    // === Mac 开发桩实现 ===
    public V4VisionMasterService()
    {
        System.Diagnostics.Debug.WriteLine("[V4VisionMasterService] Mac 环境，使用桩实现");
    }

    public Task<bool> ConnectAsync(string ip, int port)
    {
        _isConnected = false;
        OnConnectionStateChanged?.Invoke(false);
        return Task.FromResult(false);
    }

    public Task DisconnectAsync()
    {
        _isConnected = false;
        OnConnectionStateChanged?.Invoke(false);
        return Task.CompletedTask;
    }

    public bool LoadSolution(string solutionPath, string procedureName = "")
    {
        System.Diagnostics.Debug.WriteLine($"[V4VisionMasterService] LoadSolution (桩): {solutionPath}");
        return false;
    }

    public void RunOnce()
    {
        System.Diagnostics.Debug.WriteLine("[V4VisionMasterService] RunOnce (桩，无操作)");
    }

    public void ToggleContinuousRun()
    {
        System.Diagnostics.Debug.WriteLine("[V4VisionMasterService] ToggleContinuousRun (桩，无操作)");
    }

    public void SetContinuousRun(bool enable)
    {
        System.Diagnostics.Debug.WriteLine($"[V4VisionMasterService] SetContinuousRun (桩，无操作): {enable}");
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
#endif

    // === 通用接口实现 ===
    public Task SendConfigAsync(VisionMasterConfigDto config)
    {
        return Task.CompletedTask;
    }

    public Task StartTaskAsync(Guid taskId)
    {
        _currentTaskId = taskId;
        return Task.CompletedTask;
    }

    public Task StopTaskAsync(Guid taskId)
    {
        return Task.CompletedTask;
    }
}