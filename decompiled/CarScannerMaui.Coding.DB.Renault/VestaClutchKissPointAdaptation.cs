using System;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Renault;

internal class VestaClutchKissPointAdaptation : VestaAMTProcedure
{
	public VestaClutchKissPointAdaptation()
		: base("19", "3. Процедура обучения точки касания сцепления (для коробки передач АМТ)", "", "Функция обучения точки касания измеряет и сохраняет значение положения актуатора выключения сцепления, соответствующее частично включенному сцеплению, при котором появляется сигнал определенной частоты с датчика частоты вращения первичного вала коробки передач.\nДлительность процедуры: около 15 секунд.\nПосле завершения процедуры необходимо выключить зажигание и подождать не менее 60 секунд (до отключения главного реле) для корректного сохранения результатов в памяти блока управления!\nУсловия для выполнения процедуры:\n-двигатель работает в режиме холостого хода;\n-автомобиль находится в неподвижном состоянии;\n-сигнал ДЧВПВ = 0 об / мин;\n-коробка передач в нейтральном положении;\n-нет активных кодов неисправностей;\n-сигнализатор диагностики АМТ неактивен.\nПЕРЕД ЗАПУСКОМ НАЖМИТЕ И ДЕРЖИТЕ НАЖАТОЙ ПЕДАЛЬ ТОРМОЗА ДО ОКОНЧАНИЯ ВЫПОЛНЕНИЯ ПРОЦЕДУРЫ!")
	{
		HasCurrentState = true;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		string beforeCommand = $"ATSH{RequestHeader};ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATST{ATST};ATCRA{ResponseHeader}";
		string afterCommand = "ATAR;ATFCSM0";
		CustomPID customPID = new CustomPID("", "", "222E0C", "7E1", "((A*256+B)+35340)/93", UnitsHelper.Units.None, 491.0, 810.0, beforeCommand, afterCommand, IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false);
		OBDRequest oBDRequest = new OBDRequest("222E0C", RequestHeader, beforeCommand, afterCommand, Repeat: false, customPID);
		customPID.ValueChanged += Pid_ValueChanged;
		OBDRequest oBDRequest2 = new OBDRequest("10C0", RequestHeader, beforeCommand, afterCommand, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest2, oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}

	private void Pid_ValueChanged(object sender, PID e)
	{
		CustomPID customPID = (CustomPID)e;
		CurrentState = "Текущее значение обучения = " + customPID.Value.ToString("0.00");
	}
}
