using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2;

internal static class CAN11bitHelper
{
	public static string GetPossibleResponseHeader(string requestHeader, string brand, OBDRequest request)
	{
		if (request != null && request.BeforeCommands != null && request.BeforeCommands.Length != 0)
		{
			string text = request.BeforeCommands.FirstOrDefault((string text2) => text2.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
			if (text != null)
			{
				return text.ToUpperInvariant().Replace(" ", "").Replace("ATCRA", "");
			}
		}
		int result = 0;
		if (int.TryParse(requestHeader, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			if (2016 <= result && result <= 2023)
			{
				return (result + 8).ToString("X3");
			}
			switch (brand)
			{
			case "Renault":
			case "Samsung":
			case "Dacia":
			case "Nissan":
			case "Infiniti":
			case "Infinity":
				if (1952 <= result && result <= 1959)
				{
					return (result + 8).ToString("X3");
				}
				return (result + 32).ToString("X3");
			case "Mitsubishi":
				return (result + 1).ToString("X3");
			case "Porsche":
			case "Bentley":
			case "Cupra":
			case "Skoda":
			case "Volkswagen":
			case "Audi":
			case "Seat":
				return (result + 106).ToString("X3");
			case "Peugeot":
			case "Citroen":
			case "DS":
				return (result - 32).ToString("X3");
			case "Suzuki":
				if (requestHeader[0] == '2')
				{
					return "6" + requestHeader.Substring(1, 2);
				}
				return (result + 8).ToString("X3");
			case "Hover":
			case "Haval":
			case "Great Wall":
				return (result + 64).ToString("X3");
			case "Isuzu":
			case "Lifan":
			case "XPeng":
			case "ISUZU":
			case "Dongfeng":
				return (result + 128).ToString("X3");
			default:
				return (result + 8).ToString("X3");
			}
		}
		return "";
	}

	public static string GetECUName(string responseHeader, string brand, string extended_address)
	{
		try
		{
			if (responseHeader == "7E8")
			{
				return Translate.GetString("ecu_Engine");
			}
			if (responseHeader == "7E9")
			{
				return Translate.GetString("ecu_Transmission");
			}
			if (brand != null)
			{
				string text;
				switch (brand.Length)
				{
				default:
					goto end_IL_0000;
				case 10:
				{
					char c2 = brand[0];
					if (c2 != 'L')
					{
						switch (c2)
						{
						default:
							goto end_IL_0000;
						case 'V':
							if (brand == "Volkswagen")
							{
								break;
							}
							goto end_IL_0000;
						case 'M':
							if (brand == "Mitsubishi")
							{
								switch (responseHeader)
								{
								case "785":
									return "ABS";
								case "7B7":
									return "AWC 4WD";
								case "689":
									return "A/C";
								case "6A1":
									return "Dashboard";
								case "774":
									return "TPMS";
								}
							}
							goto end_IL_0000;
						}
						goto IL_04b7;
					}
					if (brand == "Land Rover")
					{
						break;
					}
					goto end_IL_0000;
				}
				case 4:
				{
					char c2 = brand[0];
					if ((uint)c2 <= 76u)
					{
						if (c2 != 'A')
						{
							if (c2 != 'F')
							{
								if (c2 == 'L' && brand == "Lada")
								{
									goto IL_18e4;
								}
							}
							else if (brand == "Ford")
							{
								goto IL_170f;
							}
						}
						else if (brand == "Audi")
						{
							goto IL_04b7;
						}
					}
					else if (c2 != 'M')
					{
						if (c2 != 'S')
						{
							if (c2 == 'Л' && brand == "Лада")
							{
								goto IL_18e4;
							}
						}
						else if (brand == "Seat")
						{
							goto IL_04b7;
						}
					}
					else if (brand == "Mini")
					{
						goto IL_12f5;
					}
					goto end_IL_0000;
				}
				case 5:
				{
					char c2 = brand[0];
					if ((uint)c2 <= 76u)
					{
						if (c2 != 'C')
						{
							if (c2 != 'D')
							{
								if (c2 == 'L' && brand == "Lexus")
								{
									goto IL_0d73;
								}
							}
							else if (brand == "Dacia")
							{
								goto IL_1931;
							}
						}
						else if (brand == "Cupra")
						{
							goto IL_04b7;
						}
					}
					else
					{
						if (c2 != 'M')
						{
							switch (c2)
							{
							default:
								goto end_IL_0000;
							case 'S':
								if (brand == "Skoda")
								{
									break;
								}
								goto end_IL_0000;
							case 'V':
								if (brand == "Volvo" && responseHeader != null)
								{
									int length = responseHeader.Length;
									if (length == 3)
									{
										switch (responseHeader[1])
										{
										case '9':
											switch (responseHeader)
											{
											case "79B":
												return "CVM";
											case "799":
												return "TRM";
											case "79C":
												return "PPM";
											case "79F":
												return "SAS";
											}
											break;
										case '2':
											switch (responseHeader)
											{
											case "72E":
												return "CEM";
											case "72F":
												return "IAM";
											case "728":
												return "DIM";
											}
											break;
										case '3':
											switch (responseHeader)
											{
											case "739":
												return "KVM";
											case "73B":
												return "CCM";
											case "73E":
												return "PAM";
											case "738":
												return "PSCM";
											case "73F":
												return "SRS/Airbag";
											}
											break;
										case 'C':
											switch (responseHeader)
											{
											case "7CC":
												return "SODL";
											case "7CE":
												return "SODR";
											case "7C9":
												return "PAC";
											}
											break;
										case 'A':
											if (!(responseHeader == "7AC"))
											{
												break;
											}
											return "AUD";
										case 'D':
											if (!(responseHeader == "7DE"))
											{
												break;
											}
											return "DABM";
										case '0':
											if (!(responseHeader == "70F"))
											{
												break;
											}
											return "TVM";
										case '8':
											if (!(responseHeader == "78C"))
											{
												break;
											}
											return "ICM";
										case '5':
											if (!(responseHeader == "75C"))
											{
												if (!(responseHeader == "75E"))
												{
													break;
												}
												return "PBM";
											}
											return "PHM";
										case '4':
											switch (responseHeader)
											{
											case "748":
												return "DDM";
											case "749":
												return "PDM";
											case "74C":
												return "PSM";
											}
											break;
										case 'S':
											if (!(responseHeader == "FSM"))
											{
												break;
											}
											return "76C";
										case '6':
											if (!(responseHeader == "768"))
											{
												break;
											}
											return "BCM";
										}
									}
								}
								goto end_IL_0000;
							}
							goto IL_04b7;
						}
						if (brand == "Mazda")
						{
							goto IL_170f;
						}
					}
					goto end_IL_0000;
				}
				case 7:
					switch (brand[3])
					{
					case 's':
						goto IL_033d;
					case 't':
						goto IL_0352;
					case 'n':
						goto IL_0367;
					case 'e':
						goto IL_037c;
					case 'a':
						goto IL_0391;
					case 'g':
						goto IL_03a6;
					case 'r':
						goto IL_03bb;
					}
					goto end_IL_0000;
				case 3:
				{
					char c2 = brand[0];
					if ((uint)c2 > 75u)
					{
						switch (c2)
						{
						default:
							goto end_IL_0000;
						case 'В':
							if (brand == "ВАЗ")
							{
								break;
							}
							goto end_IL_0000;
						case 'V':
							if (brand == "VAZ")
							{
								break;
							}
							goto end_IL_0000;
						}
						goto IL_18e4;
					}
					if (c2 != 'B')
					{
						if (c2 == 'K' && brand == "Kia")
						{
							goto IL_0b2e;
						}
					}
					else if (brand == "BMW")
					{
						goto IL_12f5;
					}
					goto end_IL_0000;
				}
				case 6:
				{
					char c2 = brand[0];
					if (c2 != 'N')
					{
						switch (c2)
						{
						default:
							goto end_IL_0000;
						case 'T':
							if (brand == "Toyota")
							{
								break;
							}
							goto end_IL_0000;
						case 'S':
							if (brand == "Subaru" && responseHeader != null)
							{
								int length = responseHeader.Length;
								if (length == 3)
								{
									switch (responseHeader[1])
									{
									case 'B':
										if (!(responseHeader == "7B8"))
										{
											break;
										}
										return "ABS";
									case '5':
										if (!(responseHeader == "75A"))
										{
											break;
										}
										return "BCM";
									case '8':
										switch (responseHeader)
										{
										case "788":
											return "SRS";
										case "78B":
											return "Dashboard";
										case "78A":
											return "Start-Stop";
										}
										break;
									case 'C':
										if (!(responseHeader == "7CC"))
										{
											break;
										}
										return "A/C, Heater";
									case 'D':
										if (!(responseHeader == "7DD"))
										{
											break;
										}
										return "Display";
									}
								}
							}
							goto end_IL_0000;
						}
						goto IL_0d73;
					}
					if (brand == "Nissan")
					{
						goto IL_1931;
					}
					goto end_IL_0000;
				}
				case 8:
					switch (brand[7])
					{
					default:
						goto end_IL_0000;
					case 'y':
						if (brand == "Infinity")
						{
							break;
						}
						goto end_IL_0000;
					case 'i':
						if (brand == "Infiniti")
						{
							break;
						}
						goto end_IL_0000;
					}
					goto IL_1931;
				case 2:
					if (brand == "DS")
					{
						goto IL_1b48;
					}
					goto end_IL_0000;
				case 11:
					if (brand == "Range Rover")
					{
						break;
					}
					goto end_IL_0000;
				case 9:
					goto end_IL_0000;
					IL_0352:
					if (brand == "Bentley")
					{
						goto IL_04b7;
					}
					goto end_IL_0000;
					IL_033d:
					if (brand == "Porsche")
					{
						goto IL_04b7;
					}
					goto end_IL_0000;
					IL_1931:
					if (responseHeader != null)
					{
						int length = responseHeader.Length;
						if (length == 3)
						{
							switch (responseHeader[2])
							{
							case 'D':
								if (!(responseHeader == "7ED"))
								{
									if (!(responseHeader == "76D"))
									{
										break;
									}
									return "IPDM";
								}
								return "Hybrid battery";
							case 'C':
								switch (responseHeader)
								{
								case "7AC":
									return "Differential lock";
								case "76C":
									return "Intelligent key";
								case "72C":
									return "Chassis";
								}
								break;
							case 'F':
								if (!(responseHeader == "75F"))
								{
									break;
								}
								return "e-4WD";
							case '9':
								if (!(responseHeader == "779"))
								{
									break;
								}
								return "Side door";
							case '2':
								if (!(responseHeader == "772"))
								{
									if (!(responseHeader == "762"))
									{
										break;
									}
									return "EPS";
								}
								return "SRS";
							case '8':
								if (!(responseHeader == "768"))
								{
									break;
								}
								return "AWD";
							case '5':
								if (!(responseHeader == "765"))
								{
									break;
								}
								return "BCM";
							case '4':
								if (!(responseHeader == "764"))
								{
									break;
								}
								return "A/C, heater, climate";
							case '3':
								if (!(responseHeader == "763"))
								{
									break;
								}
								return "Dashboard";
							case '0':
								if (!(responseHeader == "760"))
								{
									break;
								}
								return "ABS";
							}
						}
					}
					goto end_IL_0000;
					IL_18e4:
					switch (responseHeader)
					{
					case "7EB":
						return "ABS";
					case "7E7":
						return "BCM";
					case "7E5":
						return "SRS/Airbag";
					}
					goto end_IL_0000;
					IL_12f5:
					text = responseHeader.Substring(1, 2).ToUpperInvariant();
					if (text != null)
					{
						int length = text.Length;
						if (length == 2)
						{
							switch (text[1])
							{
							case '0':
								switch (text)
								{
								case "00":
									return "IPDM";
								case "20":
									return "TPMS";
								case "30":
									return "Steering";
								case "40":
									return "Entry&Start";
								case "60":
									return "Dashboard";
								}
								break;
							case '1':
								switch (text)
								{
								case "01":
									return "SRS/Airbag";
								case "21":
									return "Adaptive cruise control";
								case "31":
									return "DVD changer";
								}
								break;
							case 'B':
								if (!(text == "0B"))
								{
									break;
								}
								return Translate.GetString("ecu_Engine");
							case 'F':
								if (!(text == "0F"))
								{
									break;
								}
								return "Differential lock";
							case '2':
								if (!(text == "12"))
								{
									if (!(text == "62"))
									{
										break;
									}
									return "Central gateway";
								}
								return Translate.GetString("ecu_Engine");
							case '6':
								if (!(text == "16"))
								{
									break;
								}
								return "Active steering";
							case '8':
								switch (text)
								{
								case "18":
									return Translate.GetString("ecu_Transmission");
								case "38":
									return "Air suspension";
								case "78":
									return "Climate";
								}
								break;
							case '9':
								switch (text)
								{
								case "19":
									return "4WD";
								case "29":
									return "DSC";
								case "79":
									return "Rear heater";
								}
								break;
							case 'C':
								if (!(text == "1C"))
								{
									break;
								}
								return "Suspension";
							case 'A':
								if (!(text == "2A"))
								{
									break;
								}
								return "Parking barke";
							case '4':
								if (!(text == "64"))
								{
									break;
								}
								return "Parktronik";
							}
						}
					}
					goto end_IL_0000;
					IL_03bb:
					if (brand == "Citroen")
					{
						goto IL_1b48;
					}
					goto end_IL_0000;
					IL_03a6:
					if (brand == "Peugeot")
					{
						goto IL_1b48;
					}
					goto end_IL_0000;
					IL_1b48:
					if (responseHeader == "688")
					{
						return Translate.GetString("ecu_Engine");
					}
					if (responseHeader == "689")
					{
						return Translate.GetString("ecu_Transmission");
					}
					goto end_IL_0000;
					IL_170f:
					if (responseHeader != null)
					{
						int length = responseHeader.Length;
						if (length == 3)
						{
							switch (responseHeader[1])
							{
							case '2':
								if (!(responseHeader == "728"))
								{
									if (!(responseHeader == "72E"))
									{
										break;
									}
									return "BCM";
								}
								return "Dashboard";
							case '3':
								switch (responseHeader)
								{
								case "738":
									return "Steering";
								case "739":
									return "Access system";
								case "73C":
									return "AFS/ALM";
								case "73F":
									return "SRS/Airbag";
								}
								break;
							case '4':
								if (!(responseHeader == "74C"))
								{
									break;
								}
								return "Driver seat";
							case '5':
								if (!(responseHeader == "75C"))
								{
									if (!(responseHeader == "75E"))
									{
										break;
									}
									return "Parking brake";
								}
								return "DCM";
							case '6':
								if (!(responseHeader == "768"))
								{
									break;
								}
								return "ABS/ESP";
							case '7':
								if (!(responseHeader == "77D"))
								{
									break;
								}
								return "Rear door";
							case '8':
								if (!(responseHeader == "78C"))
								{
									break;
								}
								return "Multimedia";
							case 'A':
								if (!(responseHeader == "7AC"))
								{
									break;
								}
								return "Amplifier";
							}
						}
					}
					goto end_IL_0000;
					IL_04b7:
					if (responseHeader != null)
					{
						int length = responseHeader.Length;
						if (length == 3)
						{
							switch (responseHeader[2])
							{
							case 'D':
								switch (responseHeader)
								{
								case "77D":
									return Translate.GetString("ecu_Abs");
								case "7DD":
									return "Infotaiment system";
								case "78D":
									return "Trunk electric";
								case "7ED":
									return "Hybrid battery management";
								}
								break;
							case 'C':
								switch (responseHeader)
								{
								case "77C":
									return "EPS";
								case "79C":
									return "Start/Access Authorization";
								case "84C":
									return Translate.GetString("ecu_Engine");
								case "7BC":
									return "Parking brake";
								case "7CC":
									return "Brake system sensors";
								}
								break;
							case '7':
								switch (responseHeader)
								{
								case "7B7":
									return "Front passenger seat";
								case "797":
									return "Roof";
								case "7D7":
									return "TV";
								case "787":
									return "Charge unit";
								}
								break;
							case '0':
								switch (responseHeader)
								{
								case "7B0":
									return "Climate";
								case "780":
									return "Active steering";
								case "850":
									return "Actuator";
								}
								break;
							case '8':
								switch (responseHeader)
								{
								case "778":
									return "BCM";
								case "788":
									return "Differential lock";
								case "7B8":
									return "Lane change assist";
								}
								break;
							case 'A':
								if (!(responseHeader == "7DA"))
								{
									if (!(responseHeader == "77A"))
									{
										break;
									}
									return "CAN gateway";
								}
								return "Media 1";
							case '4':
								switch (responseHeader)
								{
								case "774":
									return "Park assist";
								case "7D4":
									return "Second heater";
								case "784":
									return "Rear climate control";
								case "7B4":
									return "Driver door";
								case "7C4":
									return "Infotaiment system";
								}
								break;
							case '1':
								switch (responseHeader)
								{
								case "7C1":
									return "Adaptive cruise control";
								case "7B1":
									return "Trailer";
								case "7D1":
									return "Emergency unit";
								}
								break;
							case 'F':
								switch (responseHeader)
								{
								case "77F":
									return "SRS/Airbag";
								case "7BF":
									return "Self-levelling control unit";
								case "7AF":
									return "Central comfort unit";
								case "7CF":
									return "High-voltage battery charging management";
								}
								break;
							case '6':
								switch (responseHeader)
								{
								case "776":
									return "Steering";
								case "7B6":
									return "Driver seat";
								case "7D6":
									return "Navi";
								case "796":
									return "Special function unit";
								case "726":
									return "SRS/Airbag";
								}
								break;
							case 'E':
								switch (responseHeader)
								{
								case "77E":
									return "Dashboard";
								case "7BE":
									return "Headlight corrector";
								case "7EE":
									return "Electric drive";
								case "7AE":
									return "High-voltage battery charger";
								}
								break;
							case '2':
								if (!(responseHeader == "792"))
								{
									if (!(responseHeader == "722"))
									{
										break;
									}
									return "Rear camera";
								}
								return "Charge control";
							case '9':
								switch (responseHeader)
								{
								case "779":
									return "4WD";
								case "7D9":
									return "Acoustic system";
								case "7B9":
									return "Front assistance";
								}
								break;
							case '5':
								switch (responseHeader)
								{
								case "7A5":
									return "Brake assist";
								case "7B5":
									return "Front passenger door";
								case "775":
									return "TPMS";
								case "7D5":
									return "Phone";
								}
								break;
							case 'B':
								if (!(responseHeader == "77B"))
								{
									break;
								}
								return "Immobilizer";
							case '3':
								if (!(responseHeader == "7D3"))
								{
									break;
								}
								return "Rear camera";
							case ':':
							case ';':
							case '<':
							case '=':
							case '>':
							case '?':
							case '@':
								break;
							}
						}
					}
					goto end_IL_0000;
					IL_0d73:
					if (responseHeader != null)
					{
						int length = responseHeader.Length;
						if (length == 3)
						{
							switch (responseHeader[2])
							{
							case 'E':
								if (!(responseHeader == "72E"))
								{
									break;
								}
								return "Start/stop";
							case 'D':
								if (!(responseHeader == "70D"))
								{
									if (!(responseHeader == "74D"))
									{
										break;
									}
									return "Plug-in Control";
								}
								return "Rear motor generator";
							case 'F':
								if (!(responseHeader == "74F"))
								{
									break;
								}
								return "HV Battery";
							case 'B':
								if (!(responseHeader == "70B"))
								{
									break;
								}
								goto IL_0efd;
							case '9':
								switch (responseHeader)
								{
								case "789":
									goto IL_0efd;
								case "799":
									goto IL_0f08;
								case "7A9":
									return "EMPS";
								case "7B9":
									goto IL_0f29;
								}
								break;
							case '8':
								switch (responseHeader)
								{
								case "798":
									goto IL_0f08;
								case "7B8":
									return "ABS";
								case "7C8":
									goto IL_0f29;
								case "788":
									return "SRS/Airbag";
								case "758":
									goto IL_0f4a;
								}
								break;
							case 'C':
								{
									if (!(responseHeader == "7CC"))
									{
										break;
									}
									return "Climate";
								}
								IL_0efd:
								return "Solar Charging Control";
								IL_0f4a:
								if (!string.IsNullOrEmpty(extended_address) && extended_address == "40")
								{
									return "BCM";
								}
								return "Gateway";
								IL_0f29:
								return "Dashboard";
								IL_0f08:
								return "Radar cruise control";
							}
						}
					}
					goto end_IL_0000;
					IL_0391:
					if (brand == "Renault")
					{
						goto IL_1931;
					}
					goto end_IL_0000;
					IL_037c:
					if (brand == "Genesis")
					{
						goto IL_0b2e;
					}
					goto end_IL_0000;
					IL_0367:
					if (brand == "Hyundai")
					{
						goto IL_0b2e;
					}
					goto end_IL_0000;
					IL_0b2e:
					if (responseHeader != null)
					{
						int length = responseHeader.Length;
						if (length == 3)
						{
							switch (responseHeader[2])
							{
							case 'D':
								if (!(responseHeader == "7ED"))
								{
									if (!(responseHeader == "7CD"))
									{
										break;
									}
									return "LDC";
								}
								goto IL_0c7d;
							case '8':
								if (responseHeader == "748")
								{
									goto IL_0c7d;
								}
								if (!(responseHeader == "7A8"))
								{
									break;
								}
								goto IL_0c9e;
							case 'C':
								if (!(responseHeader == "7DC"))
								{
									if (!(responseHeader == "7EC"))
									{
										break;
									}
									return "EV BMS";
								}
								return "EPS";
							case '9':
								if (!(responseHeader == "7D9"))
								{
									break;
								}
								return "ABS";
							case 'E':
								if (!(responseHeader == "7DE"))
								{
									if (!(responseHeader == "7CE"))
									{
										break;
									}
									return "Dashboard";
								}
								goto IL_0c9e;
							case 'A':
								if (!(responseHeader == "7EA"))
								{
									if (!(responseHeader == "7DA"))
									{
										break;
									}
									return "SRS/Airbag";
								}
								return "VMCU";
							case 'B':
								if (!(responseHeader == "7BB"))
								{
									break;
								}
								return "EV HVAC";
							case 'F':
								if (!(responseHeader == "7CF"))
								{
									break;
								}
								return "ECALL";
							case ':':
							case ';':
							case '<':
							case '=':
							case '>':
							case '?':
							case '@':
								break;
								IL_0c9e:
								return "TPMS";
								IL_0c7d:
								return "4WD";
							}
						}
					}
					goto end_IL_0000;
				}
				switch (responseHeader)
				{
				case "79D":
					return "Rear differential";
				case "769":
					return "Transfer case";
				case "768":
					return "ABS";
				case "79A":
					return "Terrain response";
				}
			}
			end_IL_0000:;
		}
		catch (Exception)
		{
		}
		return responseHeader;
	}

	public static void Request_ResponseReceivedCheckForNegativeResponseAndForCancellation(OBDRequest request, string data)
	{
		if (data == null)
		{
			return;
		}
		string text = OBDDataReader.FilterHexAndNewLineOnly(data);
		string service = request.Command.Substring(0, 2);
		string value = "037F" + service + "11";
		string nr78_string = "037F" + service + "78";
		if (text.Contains(value))
		{
			App.OBDReader.GetQueueCopy().RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header && oBDRequest.Command.StartsWith(service));
		}
		else
		{
			if (text.IndexOf(nr78_string) < 0)
			{
				return;
			}
			data = OBDDataReader.FilterHexAndNewLineOnly(data);
			if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length != 1)
			{
				return;
			}
			string[] array = new string[request.BeforeCommands.Length + 2];
			Array.Copy(request.BeforeCommands, array, request.BeforeCommands.Length);
			array[^2] = "ATAT0";
			array[^1] = "ATSTFF";
			string[] array2 = new string[request.AfterCommands.Length + 2];
			Array.Copy(request.AfterCommands, array2, request.AfterCommands.Length);
			array2[^2] = "ATAT" + SharedSettings.Current.AdaptiveTimings;
			string text2 = SharedSettings.Current.GetATST();
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "32";
			}
			array2[^1] = "ATST" + text2;
			request.BeforeCommands = array;
			request.AfterCommands = array2;
			request.ResponseReceived -= Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
			request.ResponseReceived += (OBDRequest oBDRequest, string response) =>
			{
				if (response != null && oBDRequest.NR78RepeatCounter <= 3)
				{
					bool flag = false;
					bool flag2 = false;
					if (response != null && response.Contains("NO DATA"))
					{
						flag = true;
					}
					if (!flag)
					{
						string text3 = OBDDataReader.FilterHexAndNewLineOnly(response);
						string[] array3 = text3.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
						if (text3.Contains(nr78_string) && array3.Length == 1)
						{
							flag2 = true;
						}
					}
					if (flag | flag2)
					{
						oBDRequest.NR78RepeatCounter++;
						App.OBDReader.InsertRequestInQueue(oBDRequest);
					}
				}
			};
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.Insert(0, request);
			App.OBDReader.ReplaceQueue(queueCopy);
		}
	}

	internal static string GetNegativeResponseCode(OBDRequest request, string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return "";
		}
		if (data.Contains("NO DATA"))
		{
			return "";
		}
		string text = OBDDataReader.FilterHexAndNewLineOnly(data);
		string text2 = request.Command.Substring(0, 2);
		string value = "037F" + text2 + "11";
		string text3 = "037F" + text2;
		if (text.Contains(value))
		{
			return "11";
		}
		if (text.Contains(text3))
		{
			string[] array = text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			for (int num = array.Length - 1; num >= 0; num--)
			{
				if (array[num].IndexOf(request.ResponseMarker, 3) >= 0)
				{
					return "0";
				}
				int num2 = array[num].IndexOf(text3);
				if (num2 >= 0)
				{
					return array[num].Substring(num2 + text3.Length, 2);
				}
			}
		}
		return "0";
	}

	public static bool IsNoDataOrNegativeResponse(OBDRequest request, string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return true;
		}
		if (data.Contains("NO DATA"))
		{
			return true;
		}
		string negativeResponseCode = GetNegativeResponseCode(request, data);
		if (negativeResponseCode == "0" || negativeResponseCode == "00")
		{
			return false;
		}
		return true;
	}

	public static void UpdateCommandsForSTN(OBDRequest req)
	{
		List<string> list = req.BeforeCommands.ToList();
		string header = req.Header;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = list.FirstOrDefault((string text9) => text9.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
		string text5 = list.FirstOrDefault((string text9) => text9.StartsWith("ATCEA", StringComparison.OrdinalIgnoreCase) && text9 != "ATCEA");
		text3 = ((text4 == null) ? GetPossibleResponseHeader(header, SharedSettings.Current.SelectedBrand, req) : text4.Substring(5));
		text = ((text5 == null) ? "" : text5.Substring(5));
		string text6 = list.FirstOrDefault((string text9) => text9.StartsWith("ATTA", StringComparison.OrdinalIgnoreCase));
		text2 = ((text6 == null) ? "" : text6.Substring(4));
		string text7 = list.FirstOrDefault((string text9) => text9.StartsWith("ATFCSH", StringComparison.OrdinalIgnoreCase));
		string text8 = "";
		if (text7 != null)
		{
			text8 = text7.Substring(6);
		}
		if (!string.IsNullOrEmpty(text8))
		{
			string item = "STCFCPA" + text8 + text + "," + text3 + text2;
			list.Add(item);
		}
		if (string.IsNullOrEmpty(text5))
		{
			string item2 = "STCAF1," + text;
			list.Add(item2);
			list.Remove(text5);
		}
		List<string> list2 = req.AfterCommands.ToList();
		if (list2.Any((string text9) => text9 == "ATFCSM0"))
		{
			list2.Add("STCFCPC");
		}
		if (list2.Any((string text9) => text9 == "ATCEA"))
		{
			list2.Add("STCAF0");
		}
		req.BeforeCommands = list.ToArray();
		req.AfterCommands = list2.ToArray();
	}

	internal static void SetKeysForSTN(OBDRequest req)
	{
		string[] beforeCommands = req.BeforeCommands;
		if (beforeCommands != null && beforeCommands.Length != 0)
		{
			string header = req.Header;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATCRA", StringComparison.OrdinalIgnoreCase));
			string text5 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATCEA", StringComparison.OrdinalIgnoreCase) && text9 != "ATCEA");
			text3 = ((text4 == null) ? GetPossibleResponseHeader(header, SharedSettings.Current.SelectedBrand, req) : text4.Substring(5));
			text = ((text5 == null) ? "" : text5.Substring(5));
			string text6 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATTA", StringComparison.OrdinalIgnoreCase));
			text2 = ((text6 == null) ? "" : text6.Substring(4));
			string text7 = beforeCommands.FirstOrDefault((string text9) => text9.StartsWith("ATFCSH", StringComparison.OrdinalIgnoreCase));
			string text8 = "";
			if (text7 != null)
			{
				text8 = text7.Substring(6);
				req.Keys["FC_HEADER"] = text8;
				req.Keys["RCV_HEADER"] = text3;
				req.Keys["EXT_ADDR"] = text;
				req.Keys["EXT_TA"] = text2;
				req.Keys["ST_FC_REQ"] = text8 + text;
				req.Keys["ST_FC_RES"] = text3 + text2;
			}
			if (!string.IsNullOrEmpty(text5))
			{
				string value = "STCAF1," + text;
				req.Keys[text5] = value;
			}
		}
	}
}
