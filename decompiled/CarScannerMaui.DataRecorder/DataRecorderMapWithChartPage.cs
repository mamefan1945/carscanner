using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Maps;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Charts;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderMapWithChartPage.xaml")]
public class DataRecorderMapWithChartPage : AutoAdjustableContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_22
	{
		internal object[] parentValues;

		internal DataRecorderMapWithChartPage root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal NameScope _scope161;

		internal NameScope _scope162;

		internal NameScope _scope163;

		internal NameScope _scope164;

		internal NameScope _scope165;

		internal NameScope _scope166;

		internal NameScope _scope167;

		internal NameScope _scope168;

		internal NameScope _scope169;

		internal NameScope _scope170;

		internal NameScope _scope171;

		internal NameScope _scope172;

		internal NameScope _scope173;

		internal NameScope _scope174;

		internal NameScope _scope175;

		internal NameScope _scope176;

		internal NameScope _scope177;

		internal NameScope _scope178;

		internal NameScope _scope179;

		internal NameScope _scope180;

		internal NameScope _scope181;

		internal NameScope _scope182;

		internal NameScope _scope183;

		internal NameScope _scope184;

		internal NameScope _scope185;

		internal NameScope _scope186;

		internal NameScope _scope187;

		internal NameScope _scope188;

		internal NameScope _scope189;

		internal NameScope _scope190;

		internal NameScope _scope191;

		internal NameScope _scope192;

		internal NameScope _scope193;

		internal NameScope _scope194;

		internal NameScope _scope195;

		internal NameScope _scope196;

		internal NameScope _scope197;

		internal NameScope _scope198;

		internal NameScope _scope199;

		internal NameScope _scope200;

		internal NameScope _scope201;

		internal NameScope _scope202;

		internal NameScope _scope203;

		internal NameScope _scope204;

		internal NameScope _scope205;

		internal NameScope _scope206;

		internal NameScope _scope207;

		internal NameScope _scope208;

		internal NameScope _scope209;

		internal NameScope _scope210;

		internal NameScope _scope211;

		internal NameScope _scope212;

		internal NameScope _scope213;

		internal NameScope _scope214;

		internal NameScope _scope215;

		internal NameScope _scope216;

		internal NameScope _scope217;

		internal NameScope _scope218;

		internal NameScope _scope219;

		internal NameScope _scope220;

		internal NameScope _scope221;

		internal NameScope _scope222;

		internal NameScope _scope223;

		internal NameScope _scope224;

		internal NameScope _scope225;

		internal NameScope _scope226;

		internal NameScope _scope227;

		internal NameScope _scope228;

		internal NameScope _scope229;

		internal NameScope _scope230;

		internal NameScope _scope231;

		internal NameScope _scope232;

		internal NameScope _scope233;

		internal NameScope _scope234;

		internal NameScope _scope235;

		internal NameScope _scope236;

		internal NameScope _scope237;

		internal NameScope _scope238;

		internal NameScope _scope239;

		internal NameScope _scope240;

		internal NameScope _scope241;

		internal NameScope _scope242;

		internal NameScope _scope243;

		internal NameScope _scope244;

		internal NameScope _scope245;

		internal NameScope _scope246;

		internal NameScope _scope247;

		internal NameScope _scope248;

		internal NameScope _scope249;

		internal NameScope _scope250;

		internal NameScope _scope251;

		internal NameScope _scope252;

		internal NameScope _scope253;

		internal NameScope _scope254;

		internal NameScope _scope255;

		internal NameScope _scope256;

		internal NameScope _scope257;

		internal NameScope _scope258;

		internal NameScope _scope259;

		internal NameScope _scope260;

		internal NameScope _scope261;

		internal NameScope _scope262;

		internal NameScope _scope263;

		internal NameScope _scope264;

		internal NameScope _scope265;

		internal NameScope _scope266;

		internal NameScope _scope267;

		internal NameScope _scope268;

		internal NameScope _scope269;

		internal NameScope _scope270;

		internal NameScope _scope271;

		internal NameScope _scope272;

		internal NameScope _scope273;

		internal NameScope _scope274;

		internal NameScope _scope275;

		internal NameScope _scope276;

		internal NameScope _scope277;

		internal NameScope _scope278;

		internal NameScope _scope279;

		internal NameScope _scope280;

		internal NameScope _scope281;

		internal NameScope _scope282;

		internal NameScope _scope283;

		internal NameScope _scope284;

		internal NameScope _scope285;

		internal NameScope _scope286;

		internal NameScope _scope287;

		internal NameScope _scope288;

		internal NameScope _scope289;

		internal NameScope _scope290;

		internal NameScope _scope291;

		internal NameScope _scope292;

		internal NameScope _scope293;

		internal NameScope _scope294;

		internal NameScope _scope295;

		internal NameScope _scope296;

		internal NameScope _scope297;

		internal NameScope _scope298;

		internal NameScope _scope299;

		internal NameScope _scope300;

		internal NameScope _scope301;

		internal NameScope _scope302;

		internal NameScope _scope303;

		internal NameScope _scope304;

		internal NameScope _scope305;

		internal NameScope _scope306;

		internal NameScope _scope307;

		internal NameScope _scope308;

		internal NameScope _scope309;

		internal NameScope _scope310;

		internal NameScope _scope311;

		internal NameScope _scope312;

		internal NameScope _scope313;

		internal NameScope _scope314;

		internal NameScope _scope315;

		internal NameScope _scope316;

		internal NameScope _scope317;

		internal NameScope _scope318;

		internal NameScope _scope319;

		internal NameScope _scope320;

		internal NameScope _scope321;

		internal NameScope _scope322;

		internal NameScope _scope323;

		internal NameScope _scope324;

		internal NameScope _scope325;

		internal NameScope _scope326;

		internal NameScope _scope327;

		internal NameScope _scope328;

		internal NameScope _scope329;

		internal NameScope _scope330;

		internal NameScope _scope331;

		internal NameScope _scope332;

		internal NameScope _scope333;

		internal NameScope _scope334;

		internal NameScope _scope335;

		internal NameScope _scope336;

		internal NameScope _scope337;

		internal NameScope _scope338;

		internal NameScope _scope339;

		internal NameScope _scope340;

		internal NameScope _scope341;

		internal NameScope _scope342;

		internal NameScope _scope343;

		internal NameScope _scope344;

		internal NameScope _scope345;

		internal NameScope _scope346;

		internal NameScope _scope347;

		internal NameScope _scope348;

		internal NameScope _scope349;

		internal NameScope _scope350;

		internal NameScope _scope351;

		internal NameScope _scope352;

		internal NameScope _scope353;

		internal NameScope _scope354;

		internal NameScope _scope355;

		internal NameScope _scope356;

		internal NameScope _scope357;

		internal NameScope _scope358;

		internal NameScope _scope359;

		internal NameScope _scope360;

		internal NameScope _scope361;

		internal NameScope _scope362;

		internal NameScope _scope363;

		internal NameScope _scope364;

		internal NameScope _scope365;

		internal NameScope _scope366;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			NameScope nameScope162 = _scope161;
			NameScope nameScope163 = _scope162;
			NameScope nameScope164 = _scope163;
			NameScope nameScope165 = _scope164;
			NameScope nameScope166 = _scope165;
			NameScope nameScope167 = _scope166;
			NameScope nameScope168 = _scope167;
			NameScope nameScope169 = _scope168;
			NameScope nameScope170 = _scope169;
			NameScope nameScope171 = _scope170;
			NameScope nameScope172 = _scope171;
			NameScope nameScope173 = _scope172;
			NameScope nameScope174 = _scope173;
			NameScope nameScope175 = _scope174;
			NameScope nameScope176 = _scope175;
			NameScope nameScope177 = _scope176;
			NameScope nameScope178 = _scope177;
			NameScope nameScope179 = _scope178;
			NameScope nameScope180 = _scope179;
			NameScope nameScope181 = _scope180;
			NameScope nameScope182 = _scope181;
			NameScope nameScope183 = _scope182;
			NameScope nameScope184 = _scope183;
			NameScope nameScope185 = _scope184;
			NameScope nameScope186 = _scope185;
			NameScope nameScope187 = _scope186;
			NameScope nameScope188 = _scope187;
			NameScope nameScope189 = _scope188;
			NameScope nameScope190 = _scope189;
			NameScope nameScope191 = _scope190;
			NameScope nameScope192 = _scope191;
			NameScope nameScope193 = _scope192;
			NameScope nameScope194 = _scope193;
			NameScope nameScope195 = _scope194;
			NameScope nameScope196 = _scope195;
			NameScope nameScope197 = _scope196;
			NameScope nameScope198 = _scope197;
			NameScope nameScope199 = _scope198;
			NameScope nameScope200 = _scope199;
			NameScope nameScope201 = _scope200;
			NameScope nameScope202 = _scope201;
			NameScope nameScope203 = _scope202;
			NameScope nameScope204 = _scope203;
			NameScope nameScope205 = _scope204;
			NameScope nameScope206 = _scope205;
			NameScope nameScope207 = _scope206;
			NameScope nameScope208 = _scope207;
			NameScope nameScope209 = _scope208;
			NameScope nameScope210 = _scope209;
			NameScope nameScope211 = _scope210;
			NameScope nameScope212 = _scope211;
			NameScope nameScope213 = _scope212;
			NameScope nameScope214 = _scope213;
			NameScope nameScope215 = _scope214;
			NameScope nameScope216 = _scope215;
			NameScope nameScope217 = _scope216;
			NameScope nameScope218 = _scope217;
			NameScope nameScope219 = _scope218;
			NameScope nameScope220 = _scope219;
			NameScope nameScope221 = _scope220;
			NameScope nameScope222 = _scope221;
			NameScope nameScope223 = _scope222;
			NameScope nameScope224 = _scope223;
			NameScope nameScope225 = _scope224;
			NameScope nameScope226 = _scope225;
			NameScope nameScope227 = _scope226;
			NameScope nameScope228 = _scope227;
			NameScope nameScope229 = _scope228;
			NameScope nameScope230 = _scope229;
			NameScope nameScope231 = _scope230;
			NameScope nameScope232 = _scope231;
			NameScope nameScope233 = _scope232;
			NameScope nameScope234 = _scope233;
			NameScope nameScope235 = _scope234;
			NameScope nameScope236 = _scope235;
			NameScope nameScope237 = _scope236;
			NameScope nameScope238 = _scope237;
			NameScope nameScope239 = _scope238;
			NameScope nameScope240 = _scope239;
			NameScope nameScope241 = _scope240;
			NameScope nameScope242 = _scope241;
			NameScope nameScope243 = _scope242;
			NameScope nameScope244 = _scope243;
			NameScope nameScope245 = _scope244;
			NameScope nameScope246 = _scope245;
			NameScope nameScope247 = _scope246;
			NameScope nameScope248 = _scope247;
			NameScope nameScope249 = _scope248;
			NameScope nameScope250 = _scope249;
			NameScope nameScope251 = _scope250;
			NameScope nameScope252 = _scope251;
			NameScope nameScope253 = _scope252;
			NameScope nameScope254 = _scope253;
			NameScope nameScope255 = _scope254;
			NameScope nameScope256 = _scope255;
			NameScope nameScope257 = _scope256;
			NameScope nameScope258 = _scope257;
			NameScope nameScope259 = _scope258;
			NameScope nameScope260 = _scope259;
			NameScope nameScope261 = _scope260;
			NameScope nameScope262 = _scope261;
			NameScope nameScope263 = _scope262;
			NameScope nameScope264 = _scope263;
			NameScope nameScope265 = _scope264;
			NameScope nameScope266 = _scope265;
			NameScope nameScope267 = _scope266;
			NameScope nameScope268 = _scope267;
			NameScope nameScope269 = _scope268;
			NameScope nameScope270 = _scope269;
			NameScope nameScope271 = _scope270;
			NameScope nameScope272 = _scope271;
			NameScope nameScope273 = _scope272;
			NameScope nameScope274 = _scope273;
			NameScope nameScope275 = _scope274;
			NameScope nameScope276 = _scope275;
			NameScope nameScope277 = _scope276;
			NameScope nameScope278 = _scope277;
			NameScope nameScope279 = _scope278;
			NameScope nameScope280 = _scope279;
			NameScope nameScope281 = _scope280;
			NameScope nameScope282 = _scope281;
			NameScope nameScope283 = _scope282;
			NameScope nameScope284 = _scope283;
			NameScope nameScope285 = _scope284;
			NameScope nameScope286 = _scope285;
			NameScope nameScope287 = _scope286;
			NameScope nameScope288 = _scope287;
			NameScope nameScope289 = _scope288;
			NameScope nameScope290 = _scope289;
			NameScope nameScope291 = _scope290;
			NameScope nameScope292 = _scope291;
			NameScope nameScope293 = _scope292;
			NameScope nameScope294 = _scope293;
			NameScope nameScope295 = _scope294;
			NameScope nameScope296 = _scope295;
			NameScope nameScope297 = _scope296;
			NameScope nameScope298 = _scope297;
			NameScope nameScope299 = _scope298;
			NameScope nameScope300 = _scope299;
			NameScope nameScope301 = _scope300;
			NameScope nameScope302 = _scope301;
			NameScope nameScope303 = _scope302;
			NameScope nameScope304 = _scope303;
			NameScope nameScope305 = _scope304;
			NameScope nameScope306 = _scope305;
			NameScope nameScope307 = _scope306;
			NameScope nameScope308 = _scope307;
			NameScope nameScope309 = _scope308;
			NameScope nameScope310 = _scope309;
			NameScope nameScope311 = _scope310;
			NameScope nameScope312 = _scope311;
			NameScope nameScope313 = _scope312;
			NameScope nameScope314 = _scope313;
			NameScope nameScope315 = _scope314;
			NameScope nameScope316 = _scope315;
			NameScope nameScope317 = _scope316;
			NameScope nameScope318 = _scope317;
			NameScope nameScope319 = _scope318;
			NameScope nameScope320 = _scope319;
			NameScope nameScope321 = _scope320;
			NameScope nameScope322 = _scope321;
			NameScope nameScope323 = _scope322;
			NameScope nameScope324 = _scope323;
			NameScope nameScope325 = _scope324;
			NameScope nameScope326 = _scope325;
			NameScope nameScope327 = _scope326;
			NameScope nameScope328 = _scope327;
			NameScope nameScope329 = _scope328;
			NameScope nameScope330 = _scope329;
			NameScope nameScope331 = _scope330;
			NameScope nameScope332 = _scope331;
			NameScope nameScope333 = _scope332;
			NameScope nameScope334 = _scope333;
			NameScope nameScope335 = _scope334;
			NameScope nameScope336 = _scope335;
			NameScope nameScope337 = _scope336;
			NameScope nameScope338 = _scope337;
			NameScope nameScope339 = _scope338;
			NameScope nameScope340 = _scope339;
			NameScope nameScope341 = _scope340;
			NameScope nameScope342 = _scope341;
			NameScope nameScope343 = _scope342;
			NameScope nameScope344 = _scope343;
			NameScope nameScope345 = _scope344;
			NameScope nameScope346 = _scope345;
			NameScope nameScope347 = _scope346;
			NameScope nameScope348 = _scope347;
			NameScope nameScope349 = _scope348;
			NameScope nameScope350 = _scope349;
			NameScope nameScope351 = _scope350;
			NameScope nameScope352 = _scope351;
			NameScope nameScope353 = _scope352;
			NameScope nameScope354 = _scope353;
			NameScope nameScope355 = _scope354;
			NameScope nameScope356 = _scope355;
			NameScope nameScope357 = _scope356;
			NameScope nameScope358 = _scope357;
			NameScope nameScope359 = _scope358;
			NameScope nameScope360 = _scope359;
			NameScope nameScope361 = _scope360;
			NameScope nameScope362 = _scope361;
			NameScope nameScope363 = _scope362;
			NameScope nameScope364 = _scope363;
			NameScope nameScope365 = _scope364;
			NameScope nameScope366 = _scope365;
			NameScope nameScope367 = _scope366;
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label = new Label();
			Border border = new Border();
			NameScope nameScope368 = new NameScope();
			NameScope.SetNameScope(border, nameScope368);
			label.transientNamescope = nameScope368;
			formattedString.transientNamescope = nameScope368;
			span.transientNamescope = nameScope368;
			span2.transientNamescope = nameScope368;
			span3.transientNamescope = nameScope368;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			border.SetBinding(VisualElement.BackgroundProperty, binding);
			label.SetValue(Label.FontSizeProperty, 12.0);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension2.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding2);
			label.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension3.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
			span.SetBinding(Span.TextProperty, binding3);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension4.StringFormat = "{0:0.####}";
			bindingExtension4.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider4);
			span3.SetBinding(Span.TextProperty, binding4);
			formattedString.Spans.Add(span3);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label);
			return border;
		}
	}

	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_23
	{
		internal object[] parentValues;

		internal DataRecorderMapWithChartPage root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal NameScope _scope161;

		internal NameScope _scope162;

		internal NameScope _scope163;

		internal NameScope _scope164;

		internal NameScope _scope165;

		internal NameScope _scope166;

		internal NameScope _scope167;

		internal NameScope _scope168;

		internal NameScope _scope169;

		internal NameScope _scope170;

		internal NameScope _scope171;

		internal NameScope _scope172;

		internal NameScope _scope173;

		internal NameScope _scope174;

		internal NameScope _scope175;

		internal NameScope _scope176;

		internal NameScope _scope177;

		internal NameScope _scope178;

		internal NameScope _scope179;

		internal NameScope _scope180;

		internal NameScope _scope181;

		internal NameScope _scope182;

		internal NameScope _scope183;

		internal NameScope _scope184;

		internal NameScope _scope185;

		internal NameScope _scope186;

		internal NameScope _scope187;

		internal NameScope _scope188;

		internal NameScope _scope189;

		internal NameScope _scope190;

		internal NameScope _scope191;

		internal NameScope _scope192;

		internal NameScope _scope193;

		internal NameScope _scope194;

		internal NameScope _scope195;

		internal NameScope _scope196;

		internal NameScope _scope197;

		internal NameScope _scope198;

		internal NameScope _scope199;

		internal NameScope _scope200;

		internal NameScope _scope201;

		internal NameScope _scope202;

		internal NameScope _scope203;

		internal NameScope _scope204;

		internal NameScope _scope205;

		internal NameScope _scope206;

		internal NameScope _scope207;

		internal NameScope _scope208;

		internal NameScope _scope209;

		internal NameScope _scope210;

		internal NameScope _scope211;

		internal NameScope _scope212;

		internal NameScope _scope213;

		internal NameScope _scope214;

		internal NameScope _scope215;

		internal NameScope _scope216;

		internal NameScope _scope217;

		internal NameScope _scope218;

		internal NameScope _scope219;

		internal NameScope _scope220;

		internal NameScope _scope221;

		internal NameScope _scope222;

		internal NameScope _scope223;

		internal NameScope _scope224;

		internal NameScope _scope225;

		internal NameScope _scope226;

		internal NameScope _scope227;

		internal NameScope _scope228;

		internal NameScope _scope229;

		internal NameScope _scope230;

		internal NameScope _scope231;

		internal NameScope _scope232;

		internal NameScope _scope233;

		internal NameScope _scope234;

		internal NameScope _scope235;

		internal NameScope _scope236;

		internal NameScope _scope237;

		internal NameScope _scope238;

		internal NameScope _scope239;

		internal NameScope _scope240;

		internal NameScope _scope241;

		internal NameScope _scope242;

		internal NameScope _scope243;

		internal NameScope _scope244;

		internal NameScope _scope245;

		internal NameScope _scope246;

		internal NameScope _scope247;

		internal NameScope _scope248;

		internal NameScope _scope249;

		internal NameScope _scope250;

		internal NameScope _scope251;

		internal NameScope _scope252;

		internal NameScope _scope253;

		internal NameScope _scope254;

		internal NameScope _scope255;

		internal NameScope _scope256;

		internal NameScope _scope257;

		internal NameScope _scope258;

		internal NameScope _scope259;

		internal NameScope _scope260;

		internal NameScope _scope261;

		internal NameScope _scope262;

		internal NameScope _scope263;

		internal NameScope _scope264;

		internal NameScope _scope265;

		internal NameScope _scope266;

		internal NameScope _scope267;

		internal NameScope _scope268;

		internal NameScope _scope269;

		internal NameScope _scope270;

		internal NameScope _scope271;

		internal NameScope _scope272;

		internal NameScope _scope273;

		internal NameScope _scope274;

		internal NameScope _scope275;

		internal NameScope _scope276;

		internal NameScope _scope277;

		internal NameScope _scope278;

		internal NameScope _scope279;

		internal NameScope _scope280;

		internal NameScope _scope281;

		internal NameScope _scope282;

		internal NameScope _scope283;

		internal NameScope _scope284;

		internal NameScope _scope285;

		internal NameScope _scope286;

		internal NameScope _scope287;

		internal NameScope _scope288;

		internal NameScope _scope289;

		internal NameScope _scope290;

		internal NameScope _scope291;

		internal NameScope _scope292;

		internal NameScope _scope293;

		internal NameScope _scope294;

		internal NameScope _scope295;

		internal NameScope _scope296;

		internal NameScope _scope297;

		internal NameScope _scope298;

		internal NameScope _scope299;

		internal NameScope _scope300;

		internal NameScope _scope301;

		internal NameScope _scope302;

		internal NameScope _scope303;

		internal NameScope _scope304;

		internal NameScope _scope305;

		internal NameScope _scope306;

		internal NameScope _scope307;

		internal NameScope _scope308;

		internal NameScope _scope309;

		internal NameScope _scope310;

		internal NameScope _scope311;

		internal NameScope _scope312;

		internal NameScope _scope313;

		internal NameScope _scope314;

		internal NameScope _scope315;

		internal NameScope _scope316;

		internal NameScope _scope317;

		internal NameScope _scope318;

		internal NameScope _scope319;

		internal NameScope _scope320;

		internal NameScope _scope321;

		internal NameScope _scope322;

		internal NameScope _scope323;

		internal NameScope _scope324;

		internal NameScope _scope325;

		internal NameScope _scope326;

		internal NameScope _scope327;

		internal NameScope _scope328;

		internal NameScope _scope329;

		internal NameScope _scope330;

		internal NameScope _scope331;

		internal NameScope _scope332;

		internal NameScope _scope333;

		internal NameScope _scope334;

		internal NameScope _scope335;

		internal NameScope _scope336;

		internal NameScope _scope337;

		internal NameScope _scope338;

		internal NameScope _scope339;

		internal NameScope _scope340;

		internal NameScope _scope341;

		internal NameScope _scope342;

		internal NameScope _scope343;

		internal NameScope _scope344;

		internal NameScope _scope345;

		internal NameScope _scope346;

		internal NameScope _scope347;

		internal NameScope _scope348;

		internal NameScope _scope349;

		internal NameScope _scope350;

		internal NameScope _scope351;

		internal NameScope _scope352;

		internal NameScope _scope353;

		internal NameScope _scope354;

		internal NameScope _scope355;

		internal NameScope _scope356;

		internal NameScope _scope357;

		internal NameScope _scope358;

		internal NameScope _scope359;

		internal NameScope _scope360;

		internal NameScope _scope361;

		internal NameScope _scope362;

		internal NameScope _scope363;

		internal NameScope _scope364;

		internal NameScope _scope365;

		internal NameScope _scope366;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			NameScope nameScope162 = _scope161;
			NameScope nameScope163 = _scope162;
			NameScope nameScope164 = _scope163;
			NameScope nameScope165 = _scope164;
			NameScope nameScope166 = _scope165;
			NameScope nameScope167 = _scope166;
			NameScope nameScope168 = _scope167;
			NameScope nameScope169 = _scope168;
			NameScope nameScope170 = _scope169;
			NameScope nameScope171 = _scope170;
			NameScope nameScope172 = _scope171;
			NameScope nameScope173 = _scope172;
			NameScope nameScope174 = _scope173;
			NameScope nameScope175 = _scope174;
			NameScope nameScope176 = _scope175;
			NameScope nameScope177 = _scope176;
			NameScope nameScope178 = _scope177;
			NameScope nameScope179 = _scope178;
			NameScope nameScope180 = _scope179;
			NameScope nameScope181 = _scope180;
			NameScope nameScope182 = _scope181;
			NameScope nameScope183 = _scope182;
			NameScope nameScope184 = _scope183;
			NameScope nameScope185 = _scope184;
			NameScope nameScope186 = _scope185;
			NameScope nameScope187 = _scope186;
			NameScope nameScope188 = _scope187;
			NameScope nameScope189 = _scope188;
			NameScope nameScope190 = _scope189;
			NameScope nameScope191 = _scope190;
			NameScope nameScope192 = _scope191;
			NameScope nameScope193 = _scope192;
			NameScope nameScope194 = _scope193;
			NameScope nameScope195 = _scope194;
			NameScope nameScope196 = _scope195;
			NameScope nameScope197 = _scope196;
			NameScope nameScope198 = _scope197;
			NameScope nameScope199 = _scope198;
			NameScope nameScope200 = _scope199;
			NameScope nameScope201 = _scope200;
			NameScope nameScope202 = _scope201;
			NameScope nameScope203 = _scope202;
			NameScope nameScope204 = _scope203;
			NameScope nameScope205 = _scope204;
			NameScope nameScope206 = _scope205;
			NameScope nameScope207 = _scope206;
			NameScope nameScope208 = _scope207;
			NameScope nameScope209 = _scope208;
			NameScope nameScope210 = _scope209;
			NameScope nameScope211 = _scope210;
			NameScope nameScope212 = _scope211;
			NameScope nameScope213 = _scope212;
			NameScope nameScope214 = _scope213;
			NameScope nameScope215 = _scope214;
			NameScope nameScope216 = _scope215;
			NameScope nameScope217 = _scope216;
			NameScope nameScope218 = _scope217;
			NameScope nameScope219 = _scope218;
			NameScope nameScope220 = _scope219;
			NameScope nameScope221 = _scope220;
			NameScope nameScope222 = _scope221;
			NameScope nameScope223 = _scope222;
			NameScope nameScope224 = _scope223;
			NameScope nameScope225 = _scope224;
			NameScope nameScope226 = _scope225;
			NameScope nameScope227 = _scope226;
			NameScope nameScope228 = _scope227;
			NameScope nameScope229 = _scope228;
			NameScope nameScope230 = _scope229;
			NameScope nameScope231 = _scope230;
			NameScope nameScope232 = _scope231;
			NameScope nameScope233 = _scope232;
			NameScope nameScope234 = _scope233;
			NameScope nameScope235 = _scope234;
			NameScope nameScope236 = _scope235;
			NameScope nameScope237 = _scope236;
			NameScope nameScope238 = _scope237;
			NameScope nameScope239 = _scope238;
			NameScope nameScope240 = _scope239;
			NameScope nameScope241 = _scope240;
			NameScope nameScope242 = _scope241;
			NameScope nameScope243 = _scope242;
			NameScope nameScope244 = _scope243;
			NameScope nameScope245 = _scope244;
			NameScope nameScope246 = _scope245;
			NameScope nameScope247 = _scope246;
			NameScope nameScope248 = _scope247;
			NameScope nameScope249 = _scope248;
			NameScope nameScope250 = _scope249;
			NameScope nameScope251 = _scope250;
			NameScope nameScope252 = _scope251;
			NameScope nameScope253 = _scope252;
			NameScope nameScope254 = _scope253;
			NameScope nameScope255 = _scope254;
			NameScope nameScope256 = _scope255;
			NameScope nameScope257 = _scope256;
			NameScope nameScope258 = _scope257;
			NameScope nameScope259 = _scope258;
			NameScope nameScope260 = _scope259;
			NameScope nameScope261 = _scope260;
			NameScope nameScope262 = _scope261;
			NameScope nameScope263 = _scope262;
			NameScope nameScope264 = _scope263;
			NameScope nameScope265 = _scope264;
			NameScope nameScope266 = _scope265;
			NameScope nameScope267 = _scope266;
			NameScope nameScope268 = _scope267;
			NameScope nameScope269 = _scope268;
			NameScope nameScope270 = _scope269;
			NameScope nameScope271 = _scope270;
			NameScope nameScope272 = _scope271;
			NameScope nameScope273 = _scope272;
			NameScope nameScope274 = _scope273;
			NameScope nameScope275 = _scope274;
			NameScope nameScope276 = _scope275;
			NameScope nameScope277 = _scope276;
			NameScope nameScope278 = _scope277;
			NameScope nameScope279 = _scope278;
			NameScope nameScope280 = _scope279;
			NameScope nameScope281 = _scope280;
			NameScope nameScope282 = _scope281;
			NameScope nameScope283 = _scope282;
			NameScope nameScope284 = _scope283;
			NameScope nameScope285 = _scope284;
			NameScope nameScope286 = _scope285;
			NameScope nameScope287 = _scope286;
			NameScope nameScope288 = _scope287;
			NameScope nameScope289 = _scope288;
			NameScope nameScope290 = _scope289;
			NameScope nameScope291 = _scope290;
			NameScope nameScope292 = _scope291;
			NameScope nameScope293 = _scope292;
			NameScope nameScope294 = _scope293;
			NameScope nameScope295 = _scope294;
			NameScope nameScope296 = _scope295;
			NameScope nameScope297 = _scope296;
			NameScope nameScope298 = _scope297;
			NameScope nameScope299 = _scope298;
			NameScope nameScope300 = _scope299;
			NameScope nameScope301 = _scope300;
			NameScope nameScope302 = _scope301;
			NameScope nameScope303 = _scope302;
			NameScope nameScope304 = _scope303;
			NameScope nameScope305 = _scope304;
			NameScope nameScope306 = _scope305;
			NameScope nameScope307 = _scope306;
			NameScope nameScope308 = _scope307;
			NameScope nameScope309 = _scope308;
			NameScope nameScope310 = _scope309;
			NameScope nameScope311 = _scope310;
			NameScope nameScope312 = _scope311;
			NameScope nameScope313 = _scope312;
			NameScope nameScope314 = _scope313;
			NameScope nameScope315 = _scope314;
			NameScope nameScope316 = _scope315;
			NameScope nameScope317 = _scope316;
			NameScope nameScope318 = _scope317;
			NameScope nameScope319 = _scope318;
			NameScope nameScope320 = _scope319;
			NameScope nameScope321 = _scope320;
			NameScope nameScope322 = _scope321;
			NameScope nameScope323 = _scope322;
			NameScope nameScope324 = _scope323;
			NameScope nameScope325 = _scope324;
			NameScope nameScope326 = _scope325;
			NameScope nameScope327 = _scope326;
			NameScope nameScope328 = _scope327;
			NameScope nameScope329 = _scope328;
			NameScope nameScope330 = _scope329;
			NameScope nameScope331 = _scope330;
			NameScope nameScope332 = _scope331;
			NameScope nameScope333 = _scope332;
			NameScope nameScope334 = _scope333;
			NameScope nameScope335 = _scope334;
			NameScope nameScope336 = _scope335;
			NameScope nameScope337 = _scope336;
			NameScope nameScope338 = _scope337;
			NameScope nameScope339 = _scope338;
			NameScope nameScope340 = _scope339;
			NameScope nameScope341 = _scope340;
			NameScope nameScope342 = _scope341;
			NameScope nameScope343 = _scope342;
			NameScope nameScope344 = _scope343;
			NameScope nameScope345 = _scope344;
			NameScope nameScope346 = _scope345;
			NameScope nameScope347 = _scope346;
			NameScope nameScope348 = _scope347;
			NameScope nameScope349 = _scope348;
			NameScope nameScope350 = _scope349;
			NameScope nameScope351 = _scope350;
			NameScope nameScope352 = _scope351;
			NameScope nameScope353 = _scope352;
			NameScope nameScope354 = _scope353;
			NameScope nameScope355 = _scope354;
			NameScope nameScope356 = _scope355;
			NameScope nameScope357 = _scope356;
			NameScope nameScope358 = _scope357;
			NameScope nameScope359 = _scope358;
			NameScope nameScope360 = _scope359;
			NameScope nameScope361 = _scope360;
			NameScope nameScope362 = _scope361;
			NameScope nameScope363 = _scope362;
			NameScope nameScope364 = _scope363;
			NameScope nameScope365 = _scope364;
			NameScope nameScope366 = _scope365;
			NameScope nameScope367 = _scope366;
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope368 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope368);
			label.transientNamescope = nameScope368;
			label2.transientNamescope = nameScope368;
			formattedString.transientNamescope = nameScope368;
			span.transientNamescope = nameScope368;
			span2.transientNamescope = nameScope368;
			span3.transientNamescope = nameScope368;
			grid.transientNamescope = nameScope368;
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 5.0));
			grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid2.SetValue(VisualElement.MinimumHeightRequestProperty, 32.0);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 2.0);
			label.SetValue(Grid.RowProperty, 0);
			bindingExtension.Mode = BindingMode.OneTime;
			bindingExtension.Path = "DataRecord.Name";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			label.SetBinding(Label.TextProperty, binding);
			grid2.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "TextValue";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			span.SetBinding(Span.TextProperty, binding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension3.Mode = BindingMode.OneTime;
			bindingExtension3.Path = "AdaptedUnitsTitle";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
			span3.SetBinding(Span.TextProperty, binding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid2.Children.Add(label2);
			grid.SetValue(Grid.RowProperty, 2);
			staticResourceExtension.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array, 3, length);
			array[0] = appThemeBindingExtension;
			array[1] = grid;
			array[2] = grid2;
			object obj;
			xamlServiceProvider4.Add(typeFromHandle4, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope368, nameScope368, nameScope368, nameScope368, nameScope11, nameScope6, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			object dark = staticResourceExtension3.ProvideValue(xamlServiceProvider4);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension2.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = appThemeBindingExtension;
			array2[1] = grid;
			array2[2] = grid2;
			object obj2;
			xamlServiceProvider5.Add(typeFromHandle5, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope368, nameScope368, nameScope368, nameScope368, nameScope11, nameScope6, nameScope }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			object light = staticResourceExtension4.ProvideValue(xamlServiceProvider5);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding4);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_24
	{
		internal object[] parentValues;

		internal DataRecorderMapWithChartPage root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal NameScope _scope161;

		internal NameScope _scope162;

		internal NameScope _scope163;

		internal NameScope _scope164;

		internal NameScope _scope165;

		internal NameScope _scope166;

		internal NameScope _scope167;

		internal NameScope _scope168;

		internal NameScope _scope169;

		internal NameScope _scope170;

		internal NameScope _scope171;

		internal NameScope _scope172;

		internal NameScope _scope173;

		internal NameScope _scope174;

		internal NameScope _scope175;

		internal NameScope _scope176;

		internal NameScope _scope177;

		internal NameScope _scope178;

		internal NameScope _scope179;

		internal NameScope _scope180;

		internal NameScope _scope181;

		internal NameScope _scope182;

		internal NameScope _scope183;

		internal NameScope _scope184;

		internal NameScope _scope185;

		internal NameScope _scope186;

		internal NameScope _scope187;

		internal NameScope _scope188;

		internal NameScope _scope189;

		internal NameScope _scope190;

		internal NameScope _scope191;

		internal NameScope _scope192;

		internal NameScope _scope193;

		internal NameScope _scope194;

		internal NameScope _scope195;

		internal NameScope _scope196;

		internal NameScope _scope197;

		internal NameScope _scope198;

		internal NameScope _scope199;

		internal NameScope _scope200;

		internal NameScope _scope201;

		internal NameScope _scope202;

		internal NameScope _scope203;

		internal NameScope _scope204;

		internal NameScope _scope205;

		internal NameScope _scope206;

		internal NameScope _scope207;

		internal NameScope _scope208;

		internal NameScope _scope209;

		internal NameScope _scope210;

		internal NameScope _scope211;

		internal NameScope _scope212;

		internal NameScope _scope213;

		internal NameScope _scope214;

		internal NameScope _scope215;

		internal NameScope _scope216;

		internal NameScope _scope217;

		internal NameScope _scope218;

		internal NameScope _scope219;

		internal NameScope _scope220;

		internal NameScope _scope221;

		internal NameScope _scope222;

		internal NameScope _scope223;

		internal NameScope _scope224;

		internal NameScope _scope225;

		internal NameScope _scope226;

		internal NameScope _scope227;

		internal NameScope _scope228;

		internal NameScope _scope229;

		internal NameScope _scope230;

		internal NameScope _scope231;

		internal NameScope _scope232;

		internal NameScope _scope233;

		internal NameScope _scope234;

		internal NameScope _scope235;

		internal NameScope _scope236;

		internal NameScope _scope237;

		internal NameScope _scope238;

		internal NameScope _scope239;

		internal NameScope _scope240;

		internal NameScope _scope241;

		internal NameScope _scope242;

		internal NameScope _scope243;

		internal NameScope _scope244;

		internal NameScope _scope245;

		internal NameScope _scope246;

		internal NameScope _scope247;

		internal NameScope _scope248;

		internal NameScope _scope249;

		internal NameScope _scope250;

		internal NameScope _scope251;

		internal NameScope _scope252;

		internal NameScope _scope253;

		internal NameScope _scope254;

		internal NameScope _scope255;

		internal NameScope _scope256;

		internal NameScope _scope257;

		internal NameScope _scope258;

		internal NameScope _scope259;

		internal NameScope _scope260;

		internal NameScope _scope261;

		internal NameScope _scope262;

		internal NameScope _scope263;

		internal NameScope _scope264;

		internal NameScope _scope265;

		internal NameScope _scope266;

		internal NameScope _scope267;

		internal NameScope _scope268;

		internal NameScope _scope269;

		internal NameScope _scope270;

		internal NameScope _scope271;

		internal NameScope _scope272;

		internal NameScope _scope273;

		internal NameScope _scope274;

		internal NameScope _scope275;

		internal NameScope _scope276;

		internal NameScope _scope277;

		internal NameScope _scope278;

		internal NameScope _scope279;

		internal NameScope _scope280;

		internal NameScope _scope281;

		internal NameScope _scope282;

		internal NameScope _scope283;

		internal NameScope _scope284;

		internal NameScope _scope285;

		internal NameScope _scope286;

		internal NameScope _scope287;

		internal NameScope _scope288;

		internal NameScope _scope289;

		internal NameScope _scope290;

		internal NameScope _scope291;

		internal NameScope _scope292;

		internal NameScope _scope293;

		internal NameScope _scope294;

		internal NameScope _scope295;

		internal NameScope _scope296;

		internal NameScope _scope297;

		internal NameScope _scope298;

		internal NameScope _scope299;

		internal NameScope _scope300;

		internal NameScope _scope301;

		internal NameScope _scope302;

		internal NameScope _scope303;

		internal NameScope _scope304;

		internal NameScope _scope305;

		internal NameScope _scope306;

		internal NameScope _scope307;

		internal NameScope _scope308;

		internal NameScope _scope309;

		internal NameScope _scope310;

		internal NameScope _scope311;

		internal NameScope _scope312;

		internal NameScope _scope313;

		internal NameScope _scope314;

		internal NameScope _scope315;

		internal NameScope _scope316;

		internal NameScope _scope317;

		internal NameScope _scope318;

		internal NameScope _scope319;

		internal NameScope _scope320;

		internal NameScope _scope321;

		internal NameScope _scope322;

		internal NameScope _scope323;

		internal NameScope _scope324;

		internal NameScope _scope325;

		internal NameScope _scope326;

		internal NameScope _scope327;

		internal NameScope _scope328;

		internal NameScope _scope329;

		internal NameScope _scope330;

		internal NameScope _scope331;

		internal NameScope _scope332;

		internal NameScope _scope333;

		internal NameScope _scope334;

		internal NameScope _scope335;

		internal NameScope _scope336;

		internal NameScope _scope337;

		internal NameScope _scope338;

		internal NameScope _scope339;

		internal NameScope _scope340;

		internal NameScope _scope341;

		internal NameScope _scope342;

		internal NameScope _scope343;

		internal NameScope _scope344;

		internal NameScope _scope345;

		internal NameScope _scope346;

		internal NameScope _scope347;

		internal NameScope _scope348;

		internal NameScope _scope349;

		internal NameScope _scope350;

		internal NameScope _scope351;

		internal NameScope _scope352;

		internal NameScope _scope353;

		internal NameScope _scope354;

		internal NameScope _scope355;

		internal NameScope _scope356;

		internal NameScope _scope357;

		internal NameScope _scope358;

		internal NameScope _scope359;

		internal NameScope _scope360;

		internal NameScope _scope361;

		internal NameScope _scope362;

		internal NameScope _scope363;

		internal NameScope _scope364;

		internal NameScope _scope365;

		internal NameScope _scope366;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			NameScope nameScope162 = _scope161;
			NameScope nameScope163 = _scope162;
			NameScope nameScope164 = _scope163;
			NameScope nameScope165 = _scope164;
			NameScope nameScope166 = _scope165;
			NameScope nameScope167 = _scope166;
			NameScope nameScope168 = _scope167;
			NameScope nameScope169 = _scope168;
			NameScope nameScope170 = _scope169;
			NameScope nameScope171 = _scope170;
			NameScope nameScope172 = _scope171;
			NameScope nameScope173 = _scope172;
			NameScope nameScope174 = _scope173;
			NameScope nameScope175 = _scope174;
			NameScope nameScope176 = _scope175;
			NameScope nameScope177 = _scope176;
			NameScope nameScope178 = _scope177;
			NameScope nameScope179 = _scope178;
			NameScope nameScope180 = _scope179;
			NameScope nameScope181 = _scope180;
			NameScope nameScope182 = _scope181;
			NameScope nameScope183 = _scope182;
			NameScope nameScope184 = _scope183;
			NameScope nameScope185 = _scope184;
			NameScope nameScope186 = _scope185;
			NameScope nameScope187 = _scope186;
			NameScope nameScope188 = _scope187;
			NameScope nameScope189 = _scope188;
			NameScope nameScope190 = _scope189;
			NameScope nameScope191 = _scope190;
			NameScope nameScope192 = _scope191;
			NameScope nameScope193 = _scope192;
			NameScope nameScope194 = _scope193;
			NameScope nameScope195 = _scope194;
			NameScope nameScope196 = _scope195;
			NameScope nameScope197 = _scope196;
			NameScope nameScope198 = _scope197;
			NameScope nameScope199 = _scope198;
			NameScope nameScope200 = _scope199;
			NameScope nameScope201 = _scope200;
			NameScope nameScope202 = _scope201;
			NameScope nameScope203 = _scope202;
			NameScope nameScope204 = _scope203;
			NameScope nameScope205 = _scope204;
			NameScope nameScope206 = _scope205;
			NameScope nameScope207 = _scope206;
			NameScope nameScope208 = _scope207;
			NameScope nameScope209 = _scope208;
			NameScope nameScope210 = _scope209;
			NameScope nameScope211 = _scope210;
			NameScope nameScope212 = _scope211;
			NameScope nameScope213 = _scope212;
			NameScope nameScope214 = _scope213;
			NameScope nameScope215 = _scope214;
			NameScope nameScope216 = _scope215;
			NameScope nameScope217 = _scope216;
			NameScope nameScope218 = _scope217;
			NameScope nameScope219 = _scope218;
			NameScope nameScope220 = _scope219;
			NameScope nameScope221 = _scope220;
			NameScope nameScope222 = _scope221;
			NameScope nameScope223 = _scope222;
			NameScope nameScope224 = _scope223;
			NameScope nameScope225 = _scope224;
			NameScope nameScope226 = _scope225;
			NameScope nameScope227 = _scope226;
			NameScope nameScope228 = _scope227;
			NameScope nameScope229 = _scope228;
			NameScope nameScope230 = _scope229;
			NameScope nameScope231 = _scope230;
			NameScope nameScope232 = _scope231;
			NameScope nameScope233 = _scope232;
			NameScope nameScope234 = _scope233;
			NameScope nameScope235 = _scope234;
			NameScope nameScope236 = _scope235;
			NameScope nameScope237 = _scope236;
			NameScope nameScope238 = _scope237;
			NameScope nameScope239 = _scope238;
			NameScope nameScope240 = _scope239;
			NameScope nameScope241 = _scope240;
			NameScope nameScope242 = _scope241;
			NameScope nameScope243 = _scope242;
			NameScope nameScope244 = _scope243;
			NameScope nameScope245 = _scope244;
			NameScope nameScope246 = _scope245;
			NameScope nameScope247 = _scope246;
			NameScope nameScope248 = _scope247;
			NameScope nameScope249 = _scope248;
			NameScope nameScope250 = _scope249;
			NameScope nameScope251 = _scope250;
			NameScope nameScope252 = _scope251;
			NameScope nameScope253 = _scope252;
			NameScope nameScope254 = _scope253;
			NameScope nameScope255 = _scope254;
			NameScope nameScope256 = _scope255;
			NameScope nameScope257 = _scope256;
			NameScope nameScope258 = _scope257;
			NameScope nameScope259 = _scope258;
			NameScope nameScope260 = _scope259;
			NameScope nameScope261 = _scope260;
			NameScope nameScope262 = _scope261;
			NameScope nameScope263 = _scope262;
			NameScope nameScope264 = _scope263;
			NameScope nameScope265 = _scope264;
			NameScope nameScope266 = _scope265;
			NameScope nameScope267 = _scope266;
			NameScope nameScope268 = _scope267;
			NameScope nameScope269 = _scope268;
			NameScope nameScope270 = _scope269;
			NameScope nameScope271 = _scope270;
			NameScope nameScope272 = _scope271;
			NameScope nameScope273 = _scope272;
			NameScope nameScope274 = _scope273;
			NameScope nameScope275 = _scope274;
			NameScope nameScope276 = _scope275;
			NameScope nameScope277 = _scope276;
			NameScope nameScope278 = _scope277;
			NameScope nameScope279 = _scope278;
			NameScope nameScope280 = _scope279;
			NameScope nameScope281 = _scope280;
			NameScope nameScope282 = _scope281;
			NameScope nameScope283 = _scope282;
			NameScope nameScope284 = _scope283;
			NameScope nameScope285 = _scope284;
			NameScope nameScope286 = _scope285;
			NameScope nameScope287 = _scope286;
			NameScope nameScope288 = _scope287;
			NameScope nameScope289 = _scope288;
			NameScope nameScope290 = _scope289;
			NameScope nameScope291 = _scope290;
			NameScope nameScope292 = _scope291;
			NameScope nameScope293 = _scope292;
			NameScope nameScope294 = _scope293;
			NameScope nameScope295 = _scope294;
			NameScope nameScope296 = _scope295;
			NameScope nameScope297 = _scope296;
			NameScope nameScope298 = _scope297;
			NameScope nameScope299 = _scope298;
			NameScope nameScope300 = _scope299;
			NameScope nameScope301 = _scope300;
			NameScope nameScope302 = _scope301;
			NameScope nameScope303 = _scope302;
			NameScope nameScope304 = _scope303;
			NameScope nameScope305 = _scope304;
			NameScope nameScope306 = _scope305;
			NameScope nameScope307 = _scope306;
			NameScope nameScope308 = _scope307;
			NameScope nameScope309 = _scope308;
			NameScope nameScope310 = _scope309;
			NameScope nameScope311 = _scope310;
			NameScope nameScope312 = _scope311;
			NameScope nameScope313 = _scope312;
			NameScope nameScope314 = _scope313;
			NameScope nameScope315 = _scope314;
			NameScope nameScope316 = _scope315;
			NameScope nameScope317 = _scope316;
			NameScope nameScope318 = _scope317;
			NameScope nameScope319 = _scope318;
			NameScope nameScope320 = _scope319;
			NameScope nameScope321 = _scope320;
			NameScope nameScope322 = _scope321;
			NameScope nameScope323 = _scope322;
			NameScope nameScope324 = _scope323;
			NameScope nameScope325 = _scope324;
			NameScope nameScope326 = _scope325;
			NameScope nameScope327 = _scope326;
			NameScope nameScope328 = _scope327;
			NameScope nameScope329 = _scope328;
			NameScope nameScope330 = _scope329;
			NameScope nameScope331 = _scope330;
			NameScope nameScope332 = _scope331;
			NameScope nameScope333 = _scope332;
			NameScope nameScope334 = _scope333;
			NameScope nameScope335 = _scope334;
			NameScope nameScope336 = _scope335;
			NameScope nameScope337 = _scope336;
			NameScope nameScope338 = _scope337;
			NameScope nameScope339 = _scope338;
			NameScope nameScope340 = _scope339;
			NameScope nameScope341 = _scope340;
			NameScope nameScope342 = _scope341;
			NameScope nameScope343 = _scope342;
			NameScope nameScope344 = _scope343;
			NameScope nameScope345 = _scope344;
			NameScope nameScope346 = _scope345;
			NameScope nameScope347 = _scope346;
			NameScope nameScope348 = _scope347;
			NameScope nameScope349 = _scope348;
			NameScope nameScope350 = _scope349;
			NameScope nameScope351 = _scope350;
			NameScope nameScope352 = _scope351;
			NameScope nameScope353 = _scope352;
			NameScope nameScope354 = _scope353;
			NameScope nameScope355 = _scope354;
			NameScope nameScope356 = _scope355;
			NameScope nameScope357 = _scope356;
			NameScope nameScope358 = _scope357;
			NameScope nameScope359 = _scope358;
			NameScope nameScope360 = _scope359;
			NameScope nameScope361 = _scope360;
			NameScope nameScope362 = _scope361;
			NameScope nameScope363 = _scope362;
			NameScope nameScope364 = _scope363;
			NameScope nameScope365 = _scope364;
			NameScope nameScope366 = _scope365;
			NameScope nameScope367 = _scope366;
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope368 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope368);
			label.transientNamescope = nameScope368;
			label2.transientNamescope = nameScope368;
			formattedString.transientNamescope = nameScope368;
			span.transientNamescope = nameScope368;
			span2.transientNamescope = nameScope368;
			span3.transientNamescope = nameScope368;
			grid.transientNamescope = nameScope368;
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 5.0));
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid2.SetValue(VisualElement.MinimumHeightRequestProperty, 32.0);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 2.0);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "DataRecord.Name";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			label.SetBinding(Label.TextProperty, binding);
			grid2.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			label2.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "TextValue";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			span.SetBinding(Span.TextProperty, binding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "AdaptedUnitsTitle";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
			span3.SetBinding(Span.TextProperty, binding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid2.Children.Add(label2);
			grid.SetValue(Grid.RowProperty, 1);
			grid.SetValue(Grid.ColumnProperty, 0);
			grid.SetValue(Grid.ColumnSpanProperty, 2);
			staticResourceExtension.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array, 3, length);
			array[0] = appThemeBindingExtension;
			array[1] = grid;
			array[2] = grid2;
			object obj;
			xamlServiceProvider4.Add(typeFromHandle4, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope368, nameScope368, nameScope368, nameScope368, nameScope13, nameScope6, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			object dark = staticResourceExtension3.ProvideValue(xamlServiceProvider4);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension2.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = appThemeBindingExtension;
			array2[1] = grid;
			array2[2] = grid2;
			object obj2;
			xamlServiceProvider5.Add(typeFromHandle5, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope368, nameScope368, nameScope368, nameScope368, nameScope13, nameScope6, nameScope }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			object light = staticResourceExtension4.ProvideValue(xamlServiceProvider5);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding4);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	private volatile bool _isPageActive;

	private volatile bool pageLoadStarted;

	private volatile bool pageLoadFinished;

	private Timer _rotateTimer;

	private Queue<Color> chartColors = new Queue<Color>(new Color[25]
	{
		Color.FromArgb("#F44336"),
		Color.FromArgb("#2962FF"),
		Color.FromArgb("#43A047"),
		Color.FromArgb("#00ACC1"),
		Color.FromArgb("#6D4C41"),
		Color.FromArgb("#8E24AA"),
		Color.FromArgb("#FFB300"),
		Color.FromArgb("#C0CA33"),
		Color.FromArgb("#757575"),
		Color.FromArgb("#5E35B1"),
		Color.FromArgb("#3949AB"),
		Color.FromArgb("#1E88E5"),
		Color.FromArgb("#039BE5"),
		Color.FromArgb("#00897B"),
		Color.FromArgb("#7CB342"),
		Color.FromArgb("#FDD835"),
		Color.FromArgb("#FB8C00"),
		Color.FromArgb("#F4511E"),
		Color.FromArgb("#546E7A"),
		Color.FromArgb("#00C853"),
		Color.FromArgb("#AA00FF"),
		Color.FromArgb("#6200EA"),
		Color.FromArgb("#0091EA"),
		Color.FromArgb("#00B8D4"),
		Color.FromArgb("#D81B60")
	});

	private bool _IsPlaying;

	private readonly Pin _pin = new Pin
	{
		Type = PinType.Generic,
		Label = ""
	};

	private StringBuilder labelCurrentPointSb = new StringBuilder(6);

	private PointWithTime _CurrentPoint = PointWithTime.Zero;

	private List<DataRecordElementCollectionWithContainerReference> recordsItemsWithElement;

	private ToolbarItem toolbarList;

	private ToolbarItem toolbarChart;

	private List<Polyline> accentLinesList;

	private List<PointWithTime> allPositions;

	private List<PointWithTime> filteredPositions;

	private PointWithTime PointStart;

	private PointWithTime PointFinish;

	private const int MaxTotalPoints = 8000;

	private const int MaxPointsPerPolyline = 800;

	private Location _lastCameraCenter;

	private long _lastCameraMoveMs;

	private double _CurrentSpeed = 1.0;

	private int currentPointIdx;

	private Timer _debounceTimer;

	private double _pendingSliderValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Maps.Map map;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid buttonsGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnPlay;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnPause;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnStepPrev;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnStepNext;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbSpeed;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton collapseButton;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton expandButton;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton zoomModeButton;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridProgressSlider;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbStartTime;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Slider slider;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbFinishTime;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SfCartesianChart chart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis leftAxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis rightAxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis xaxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ChartLegend legend;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ChartZoomPanBehavior zoomPanBehave;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public PointWithTime CurrentPoint
	{
		get
		{
			return _CurrentPoint;
		}
		set
		{
			_CurrentPoint = value;
			int index = CurrentPoint.Index;
			labelCurrentPointSb.Clear();
			labelCurrentPointSb.Append(TimeSpan.FromSeconds(_CurrentPoint.TimeSeconds).ToString("hh\\:mm\\:ss"));
			labelCurrentPointSb.Append(" [");
			labelCurrentPointSb.Append(index.ToString());
			labelCurrentPointSb.Append("/");
			labelCurrentPointSb.Append(filteredPositions.Count.ToString());
			labelCurrentPointSb.Append("]");
		}
	}

	public bool IsPlaying
	{
		get
		{
			return _IsPlaying;
		}
		set
		{
			if (_IsPlaying != value)
			{
				_IsPlaying = value;
				if (_IsPlaying)
				{
					PlayLoopV2();
				}
			}
		}
	}

	private IDataRecordContainer Container { get; set; }

	public double[] SpeedArray { get; private set; } = new double[14]
	{
		0.1, 0.25, 0.5, 0.75, 1.0, 1.25, 1.5, 2.0, 3.0, 4.0,
		5.0, 8.0, 10.0, 15.0
	};

	public double CurrentSpeed
	{
		get
		{
			return _CurrentSpeed;
		}
		set
		{
			if (_CurrentSpeed != value)
			{
				_CurrentSpeed = value;
				OnPropertyChanged("CurrentSpeed");
				OnPropertyChanged("CurrentSpeedTitle");
			}
		}
	}

	public string CurrentSpeedTitle => CurrentSpeed + "x";

	public DataRecorderMapWithChartPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMapWithChartPage.xaml.cs", 20);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMapWithChartPage.xaml.cs", 32);
		Container = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query);
		Title = Container.Title;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		_isPageActive = true;
	}

	protected override void OnDisappearing()
	{
		_isPageActive = false;
		try
		{
			_debounceTimer?.Stop();
		}
		catch
		{
		}
		base.OnDisappearing();
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			PlatformHelper.IOSService.PopGestureEnabled = true;
		}
		base.OnNavigatedFrom(args);
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMapWithChartPage.xaml.cs", 74);
			if (OperatingSystem.IsIOS())
			{
				PlatformHelper.IOSService.PopGestureEnabled = false;
			}
			InitializeComponent();
			_rotateTimer = new Timer(500.0);
			_rotateTimer.AutoReset = false;
			_rotateTimer.Elapsed += _rotateTimer_Elapsed;
			_debounceTimer = new Timer(300.0);
			_debounceTimer.Elapsed += DebounceTimerElapsed;
			_debounceTimer.AutoReset = false;
			if (Device.Idiom == TargetIdiom.Tablet)
			{
				cv.ItemTemplate = (DataTemplate)Resources["tabletTemplate"];
			}
			else
			{
				cv.ItemTemplate = (DataTemplate)Resources["mobileTemplate"];
			}
			toolbarList = new ToolbarItem("", "toolbar_list", ToolbarList_Tapped);
			toolbarChart = new ToolbarItem("", "toolbar_charts", ToolbarChart_Tapped);
			ToolbarItems.Add(toolbarList);
			List<DataRecord> list = (from dataRecord in Container.Records.AsValueEnumerable()
				where dataRecord.IsSelected
				select dataRecord).ToList();
			if (Container.Positions.Count == 0)
			{
				return;
			}
			recordsItemsWithElement = (from dataRecord in list.AsValueEnumerable()
				select new DataRecordElementCollectionWithContainerReference(dataRecord)).ToList<DataRecord, DataRecordElementCollectionWithContainerReference>();
			AutoUpdatingListForHidingItems<DataRecordElementCollectionWithContainerReference> autoUpdatingListForHidingItems = new AutoUpdatingListForHidingItems<DataRecordElementCollectionWithContainerReference>();
			foreach (DataRecordElementCollectionWithContainerReference item2 in recordsItemsWithElement)
			{
				autoUpdatingListForHidingItems.Add(item2);
			}
			cv.ItemsSource = autoUpdatingListForHidingItems;
			allPositions = Container.Positions;
			filteredPositions = FilterPositionsV2(allPositions, list);
			DrawLineForAll();
			DrawLineStartingExistingAndSetPositionsForSelected();
			if ((from dataRecordElementCollectionWithContainerReference in recordsItemsWithElement.AsValueEnumerable()
				select dataRecordElementCollectionWithContainerReference.DataRecord.Units).Distinct<ListSelect<DataRecordElementCollectionWithContainerReference, UnitsHelper.Units>, UnitsHelper.Units>().Count<Distinct<ListSelect<DataRecordElementCollectionWithContainerReference, UnitsHelper.Units>, UnitsHelper.Units>, UnitsHelper.Units>() == 2)
			{
				BuildInterfaceFor2Units(Container, recordsItemsWithElement);
			}
			else
			{
				BuildInterfaceForManyUnits(Container, recordsItemsWithElement);
			}
			if (filteredPositions.Count > 0)
			{
				_pin.Location = filteredPositions[0].ToLocation();
				map.Pins.Add(_pin);
				slider.Minimum = filteredPositions[0].TimeSeconds;
				slider.Maximum = filteredPositions[filteredPositions.Count - 1].TimeSeconds;
				lbStartTime.Text = TimeSpan.FromSeconds(filteredPositions[0].TimeSeconds).ToString("hh\\:mm\\:ss");
				lbFinishTime.Text = TimeSpan.FromSeconds(filteredPositions[filteredPositions.Count - 1].TimeSeconds).ToString("hh\\:mm\\:ss");
				UpdateForTime(PointStart.TimeSeconds);
			}
			List<DataRecordElementCollectionWithContainerReference> list2 = recordsItemsWithElement.ToList();
			DataRecordElementCollectionWithContainerReference item = new DataRecordElementCollectionWithContainerReference(new DataRecord
			{
				Name = Translate.GetString("pid_Empty")
			});
			list2.Insert(0, item);
			Disappearing += DataRecorderMapWithChartPage_Disappearing;
			if (Width > Height)
			{
				SetHorizontalLayout();
			}
			else
			{
				SetVerticalLayout();
			}
			pageLoadFinished = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void DataRecorderMapWithChartPage_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("DataRecorderMapWithChartPage_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMapWithChartPage.xaml.cs", 158);
		try
		{
			_debounceTimer?.Stop();
		}
		catch
		{
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderMapWithChartPage.xaml.cs", 168);
		IsPlaying = false;
		return base.OnBackButtonPressed();
	}

	private void BuildInterfaceFor2Units(IDataRecordContainer Recorder, List<DataRecordElementCollectionWithContainerReference> visibleCollection)
	{
		DataTemplate trackballLabelTemplate = (DataTemplate)Resources["trackballLabelTemplate"];
		UnitsHelper.Units[] array = visibleCollection.Select((DataRecordElementCollectionWithContainerReference dataRecordElementCollectionWithContainerReference) => dataRecordElementCollectionWithContainerReference.DataRecord.Units).Distinct().ToArray();
		UnitsHelper.Units leftUnit = array[0];
		UnitsHelper.Units rightUnit = array[1];
		List<DataRecordElementCollectionWithContainerReference> list = (from dataRecordElementCollectionWithContainerReference in visibleCollection.AsValueEnumerable()
			where dataRecordElementCollectionWithContainerReference.DataRecord.Units == leftUnit
			select dataRecordElementCollectionWithContainerReference).ToList();
		(from dataRecordElementCollectionWithContainerReference in visibleCollection.AsValueEnumerable()
			where dataRecordElementCollectionWithContainerReference.DataRecord.Units == rightUnit
			select dataRecordElementCollectionWithContainerReference).ToList();
		ChartAxisTitle chartAxisTitle = new ChartAxisTitle
		{
			Text = UnitsHelper.GetCaption(leftUnit),
			Margin = new Thickness(1.0, 0.0, 0.0, 0.0),
			FontAttributes = FontAttributes.Bold,
			FontSize = (double)Application.Current.Resources["NormalFontSize"]
		};
		chartAxisTitle.SetAppThemeColor(ChartLabelStyle.TextColorProperty, (Color)Application.Current.Resources["LightChartText"], (Color)Application.Current.Resources["DarkChartText"]);
		ChartAxisTitle chartAxisTitle2 = new ChartAxisTitle
		{
			Text = UnitsHelper.GetCaption(rightUnit),
			Margin = new Thickness(0.0, 0.0, 1.0, 0.0),
			FontAttributes = FontAttributes.Bold,
			FontSize = (double)Application.Current.Resources["NormalFontSize"]
		};
		chartAxisTitle2.SetAppThemeColor(ChartLabelStyle.TextColorProperty, (Color)Application.Current.Resources["LightChartText"], (Color)Application.Current.Resources["DarkChartText"]);
		leftAxis.Title = chartAxisTitle;
		rightAxis.Title = chartAxisTitle2;
		rightAxis.IsVisible = true;
		if (chart.Series == null)
		{
			chart.Series = new ChartSeriesCollection();
		}
		foreach (DataRecordElementCollectionWithContainerReference item in visibleCollection)
		{
			FastLineSeries fastLineSeries = new FastLineSeries
			{
				ItemsSource = item.DataRecord.Elements,
				XBindingPath = "SecondsAdded",
				YBindingPath = "Value",
				Label = item.DataRecord.ShortNameWithUnits,
				IsVisibleOnLegend = true,
				BindingContext = item,
				EmptyPointMode = EmptyPointMode.Zero,
				Fill = new SolidColorBrush(chartColors.Dequeue()),
				TrackballLabelTemplate = trackballLabelTemplate
			};
			if (list.Contains(item))
			{
				fastLineSeries.YAxisName = "leftAxis";
			}
			else
			{
				fastLineSeries.YAxisName = "rightAxis";
			}
			chart.Series.Add(fastLineSeries);
		}
		xaxis.Minimum = Recorder.TimeStarted.TimeOfDay.TotalSeconds;
	}

	private void BuildInterfaceForManyUnits(IDataRecordContainer Recorder, List<DataRecordElementCollectionWithContainerReference> visibleCollection)
	{
		DataTemplate trackballLabelTemplate = (DataTemplate)Resources["trackballLabelTemplate"];
		if (chart.Series == null)
		{
			chart.Series = new ChartSeriesCollection();
		}
		foreach (DataRecordElementCollectionWithContainerReference item2 in visibleCollection)
		{
			FastLineSeries item = new FastLineSeries
			{
				ItemsSource = item2.DataRecord.Elements,
				XBindingPath = "SecondsAdded",
				YBindingPath = "Value",
				Label = item2.DataRecord.ShortNameWithUnits,
				IsVisibleOnLegend = true,
				BindingContext = item2,
				EmptyPointMode = EmptyPointMode.Zero,
				Fill = new SolidColorBrush(chartColors.Dequeue()),
				TrackballLabelTemplate = trackballLabelTemplate
			};
			chart.Series.Add(item);
		}
		xaxis.Minimum = Recorder.TimeStarted.TimeOfDay.TotalSeconds;
	}

	private void DrawLineForAll()
	{
		DrawLine(allPositions, (Color)Application.Current.Resources["LightAccentPrimary"], 6.0);
	}

	private void DrawLineStartingExistingAndSetPositionsForSelected()
	{
		if (filteredPositions != null && filteredPositions.Count != 0)
		{
			DrawLine(filteredPositions, Color.FromHex("0165B9"), 6.0);
			PointStart = filteredPositions[0];
			List<PointWithTime> list = filteredPositions;
			PointFinish = list[list.Count - 1];
		}
	}

	private static List<PointWithTime> Decimate(List<PointWithTime> src, int maxTotal)
	{
		if (src == null || src.Count <= maxTotal)
		{
			return src;
		}
		int num = (int)Math.Ceiling((double)src.Count / (double)maxTotal);
		List<PointWithTime> list = new List<PointWithTime>(Math.Min(maxTotal, src.Count / num + 1));
		for (int num2 = 0; num2 < src.Count; num2 += num)
		{
			list.Add(src[num2]);
		}
		if (list.Count != 0)
		{
			if (!(list[list.Count - 1] != src[src.Count - 1]))
			{
				goto IL_0092;
			}
		}
		list.Add(src[src.Count - 1]);
		goto IL_0092;
		IL_0092:
		return list;
	}

	private static bool IsValidCoord(double lat, double lng)
	{
		if (!double.IsFinite(lat) || !double.IsFinite(lng))
		{
			return false;
		}
		if (lat < -90.0 || lat > 90.0)
		{
			return false;
		}
		if (lng < -180.0 || lng > 180.0)
		{
			return false;
		}
		return true;
	}

	private List<Polyline> DrawLine(List<PointWithTime> positions, Color color, double thickness)
	{
		if (positions == null || positions.Count < 2)
		{
			return new List<Polyline>(0);
		}
		List<PointWithTime> list = Decimate(positions, 8000);
		List<Polyline> list2 = new List<Polyline>(list.Count / 800 + 1);
		for (int num = 0; num < list.Count; num += 800)
		{
			int num2 = Math.Min(800, list.Count - num);
			List<Location> list3 = new List<Location>(num2);
			for (int num3 = 0; num3 < num2; num3++)
			{
				Location location = list[num + num3].ToLocation();
				if (!(location == null) && IsValidCoord(location.Latitude, location.Longitude))
				{
					list3.Add(location);
				}
			}
			if (list3.Count < 2)
			{
				continue;
			}
			Polyline polyline = new Polyline
			{
				StrokeColor = color,
				StrokeWidth = (float)thickness
			};
			foreach (Location item in list3)
			{
				polyline.Geopath.Add(item);
			}
			list2.Add(polyline);
			map.MapElements.Add(polyline);
		}
		return list2;
	}

	private List<PointWithTime> FilterPositionsV2(List<PointWithTime> allPositions, List<DataRecord> records)
	{
		List<PointWithTime> list = new List<PointWithTime>(allPositions.Count);
		foreach (DataRecord record in records)
		{
			list.AddRange(from dataRecordElement in record.Elements
				where !double.IsNaN(dataRecordElement.Value)
				select new PointWithTime(dataRecordElement.Position, dataRecordElement.SecondsAdded));
		}
		list = list.OrderBy((PointWithTime pointWithTime) => pointWithTime.TimeSeconds).Distinct().ToList();
		for (int num = 0; num < list.Count; num++)
		{
			PointWithTime value = list[num];
			value.Index = num;
			list[num] = value;
		}
		return list;
	}

	private void UpdateForTime(double time)
	{
		if (filteredPositions == null || filteredPositions.Count == 0)
		{
			return;
		}
		int num = FindClosestPositionIndexForTime(time, currentPointIdx);
		if (num < 0)
		{
			return;
		}
		PointWithTime currentPoint = filteredPositions[num];
		currentPointIdx = num;
		foreach (ChartSeries item in chart.Series)
		{
			DataRecordElementCollectionWithContainerReference dataRecordElementCollectionWithContainerReference = (DataRecordElementCollectionWithContainerReference)item.BindingContext;
			item.ItemsSource = null;
			dataRecordElementCollectionWithContainerReference.UpdateForLastTime(currentPoint.TimeSeconds);
			item.ItemsSource = dataRecordElementCollectionWithContainerReference;
		}
		PointWithTime currentPoint2 = CurrentPoint;
		CurrentPoint = currentPoint;
		slider.Value = CurrentPoint.TimeSeconds;
		if (currentPoint2.X != CurrentPoint.X && currentPoint2.Y != CurrentPoint.Y)
		{
			UpdateMapMarker();
			UpdateCurrentGeoposition();
		}
	}

	private void UpdateCurrentGeoposition()
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		MapSpan visibleRegion = map.VisibleRegion;
		Location location = CurrentPoint.ToPosition();
		if (num - _lastCameraMoveMs >= 400 && (!(_lastCameraCenter != null) || !(Location.CalculateDistance(_lastCameraCenter, location, DistanceUnits.Kilometers) * 1000.0 < 25.0)))
		{
			Distance radius = ((visibleRegion == null) ? Distance.FromMeters(300.0) : visibleRegion.Radius);
			map.MoveToRegion(MapSpan.FromCenterAndRadius(location, radius));
			_lastCameraCenter = location;
			_lastCameraMoveMs = num;
		}
	}

	private void UpdateMapMarker()
	{
		Location location = CurrentPoint.ToPosition();
		_pin.Location = location;
		_pin.Label = TimeSpan.FromSeconds(CurrentPoint.TimeSeconds).ToString();
		map.Pins.Remove(_pin);
		map.Pins.Add(_pin);
	}

	private int FindClosestPositionIndexForTime(double time, int startIdx = 0)
	{
		if (filteredPositions == null || filteredPositions.Count == 0)
		{
			return -1;
		}
		startIdx = Math.Clamp(startIdx, 0, filteredPositions.Count - 1);
		double num = double.MaxValue;
		int result = startIdx;
		for (int num2 = startIdx; num2 < filteredPositions.Count; num2++)
		{
			double num3 = Math.Abs(filteredPositions[num2].TimeSeconds - time);
			if (num3 < num)
			{
				result = num2;
				num = num3;
			}
			else if (num3 > num)
			{
				break;
			}
		}
		return result;
	}

	private void ToolbarList_Tapped()
	{
		ToolbarItems.Remove(toolbarChart);
		ToolbarItems.Add(toolbarChart);
		chart.IsVisible = false;
		cv.IsVisible = true;
	}

	private void ToolbarChart_Tapped()
	{
		ToolbarItems.Remove(toolbarChart);
		ToolbarItems.Add(toolbarChart);
		chart.IsVisible = true;
		cv.IsVisible = false;
	}

	private void map_MapClicked(object sender, MapClickedEventArgs e)
	{
		PointWithTime closestRecordedPositionToClickedPosition = GetClosestRecordedPositionToClickedPosition(new Point(e.Location.Latitude, e.Location.Longitude));
		UpdateForPosition(closestRecordedPositionToClickedPosition);
	}

	private PointWithTime GetClosestRecordedPositionToClickedPosition(Point pos)
	{
		return filteredPositions.OrderBy((PointWithTime p2) => p2.GetDistanceToPoint(pos)).First();
	}

	private void UpdateForPosition(PointWithTime selectedPoint)
	{
		foreach (DataRecordElementCollectionWithContainerReference item in recordsItemsWithElement)
		{
			item.UpdateForLastTime(selectedPoint.TimeSeconds);
		}
		PointWithTime currentPoint = CurrentPoint;
		CurrentPoint = selectedPoint;
		currentPointIdx = filteredPositions.IndexOf(selectedPoint);
		slider.Value = CurrentPoint.TimeSeconds;
		if (currentPoint.X != CurrentPoint.X && currentPoint.Y != CurrentPoint.Y)
		{
			UpdateMapMarker();
			UpdateCurrentGeoposition();
		}
	}

	private void btnPlay_Clicked(object sender, EventArgs e)
	{
		IsPlaying = true;
		btnPlay.IsVisible = false;
		btnPause.IsVisible = true;
	}

	private async Task PlayLoopV2()
	{
		while (IsPlaying)
		{
			double time = CurrentPoint.TimeSeconds + 1.0 * CurrentSpeed;
			int num = FindClosestPositionIndexForTime(time, currentPointIdx);
			if (num == currentPointIdx)
			{
				btnPause_Clicked(null, null);
				break;
			}
			PointWithTime nextPoint = filteredPositions[num];
			await MainThread.InvokeOnMainThreadAsync(() =>
			{
				if (Shell.Current != null && Shell.Current.Navigation != null && Shell.Current.Navigation.NavigationStack != null && Shell.Current.Navigation.NavigationStack.Count > 0 && Shell.Current.Navigation.NavigationStack[Navigation.NavigationStack.Count - 1] == this)
				{
					UpdateForPosition(nextPoint);
				}
				else
				{
					IsPlaying = false;
				}
			});
			await Task.Delay(1000);
		}
	}

	private void btnPause_Clicked(object sender, EventArgs e)
	{
		IsPlaying = false;
		btnPlay.IsVisible = true;
		btnPause.IsVisible = false;
	}

	private void btnStepPrev_Clicked(object sender, EventArgs e)
	{
		if (IsPlaying)
		{
			int num = Array.IndexOf(SpeedArray, CurrentSpeed);
			if (num != 0)
			{
				CurrentSpeed = SpeedArray[num - 1];
			}
		}
		else
		{
			PrevStep();
		}
	}

	private void btnStepNext_Clicked(object sender, EventArgs e)
	{
		if (IsPlaying)
		{
			int num = Array.IndexOf(SpeedArray, CurrentSpeed);
			if (num != SpeedArray.Length - 1)
			{
				CurrentSpeed = SpeedArray[num + 1];
			}
		}
		else
		{
			NextStep();
		}
	}

	public void NextStep()
	{
		int num = CurrentPoint.Index + 1;
		if (num < filteredPositions.Count)
		{
			PointWithTime selectedPoint = filteredPositions[num];
			UpdateForPosition(selectedPoint);
		}
	}

	public void PrevStep()
	{
		int index = CurrentPoint.Index;
		if (index != 0)
		{
			int index2 = index - 1;
			PointWithTime selectedPoint = filteredPositions[index2];
			UpdateForPosition(selectedPoint);
		}
	}

	private void collapseButton_Clicked(object sender, EventArgs e)
	{
		gridProgressSlider.IsVisible = false;
		collapseButton.IsVisible = false;
		expandButton.IsVisible = true;
	}

	private void expandButton_Clicked(object sender, EventArgs e)
	{
		gridProgressSlider.IsVisible = true;
		collapseButton.IsVisible = true;
		expandButton.IsVisible = false;
	}

	private void zoomModeButton_Clicked(object sender, EventArgs e)
	{
		ChangeZoomMode();
	}

	private void ChangeZoomMode()
	{
		if (zoomPanBehave.ZoomMode == ZoomMode.X)
		{
			zoomPanBehave.ZoomMode = ZoomMode.XY;
			zoomModeButton.Text = "XY";
		}
		else if (zoomPanBehave.ZoomMode == ZoomMode.XY)
		{
			zoomPanBehave.ZoomMode = ZoomMode.Y;
			zoomModeButton.Text = "Y";
		}
		else if (zoomPanBehave.ZoomMode == ZoomMode.Y)
		{
			zoomPanBehave.ZoomMode = ZoomMode.X;
			zoomModeButton.Text = "X";
		}
	}

	private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		_pendingSliderValue = e.NewValue;
		_debounceTimer?.Stop();
		_debounceTimer?.Start();
	}

	private void DebounceTimerElapsed(object sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			UpdateForTime(_pendingSliderValue);
		});
	}

	private void NumericalAxis_LabelCreated(object sender, ChartAxisLabelEventArgs e)
	{
		if (sender is NumericalAxis numericalAxis && double.TryParse(e.Label, out var result))
		{
			double num = numericalAxis.VisibleMaximum - numericalAxis.VisibleMinimum;
			string text;
			if (num > 300.0)
			{
				text = "hh\\:mm";
			}
			else if (num <= 300.0 && num > 60.0)
			{
				text = "hh\\:mm\\:ss";
			}
			else
			{
				text = ((!(num > 2.0) || !(num <= 60.0)) ? "ss\\.fff" : "mm\\:ss\\.ff");
			}
			string label = TimeSpan.FromSeconds(result).ToString(text);
			e.Label = label;
		}
	}

	private void page_SizeChanged(object sender, EventArgs e)
	{
		if (pageLoadFinished)
		{
			_rotateTimer?.Stop();
			_rotateTimer?.Start();
		}
	}

	private void legend_LegendItemCreated(object sender, LegendItemEventArgs e)
	{
		if (e != null && e.LegendItem != null)
		{
			e.LegendItem.DisableBrush = Colors.Gray;
		}
	}

	private void _rotateTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		if (!pageLoadFinished || App.GetCurrentPage() != this || Width < 0.0 || Height < 0.0 || !double.IsFinite(Width) || !double.IsFinite(Height))
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				if (Width > Height)
				{
					SetHorizontalLayout();
				}
				else
				{
					SetVerticalLayout();
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private void SetHorizontalLayout()
	{
		rootGrid.RowDefinitions.Clear();
		rootGrid.ColumnDefinitions.Clear();
		rootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
		rootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		Grid.SetRow((BindableObject)map, 0);
		Grid.SetColumn((BindableObject)map, 0);
		Grid.SetRowSpan((BindableObject)map, 1);
		Grid.SetRow((BindableObject)chart, 0);
		Grid.SetColumn((BindableObject)chart, 1);
		Grid.SetRowSpan((BindableObject)chart, 1);
		Grid.SetRow((BindableObject)cv, 0);
		Grid.SetColumn((BindableObject)cv, 1);
		Grid.SetRowSpan((BindableObject)cv, 1);
		Grid.SetRow((BindableObject)gridProgressSlider, 1);
		Grid.SetColumn((BindableObject)gridProgressSlider, 0);
		Grid.SetRow((BindableObject)buttonsGrid, 1);
		Grid.SetColumn((BindableObject)buttonsGrid, 1);
		Grid.SetRow((BindableObject)activityFrame, 0);
		Grid.SetColumn((BindableObject)activityFrame, 0);
		Grid.SetRowSpan((BindableObject)activityFrame, 2);
		Grid.SetColumnSpan((BindableObject)activityFrame, 2);
		expandButton.IsVisible = false;
		gridProgressSlider.IsVisible = true;
		collapseButton.IsVisible = false;
	}

	private void SetVerticalLayout()
	{
		rootGrid.RowDefinitions.Clear();
		rootGrid.ColumnDefinitions.Clear();
		rootGrid.RowDefinitions.Add(new RowDefinition(new GridLength(0.4, GridUnitType.Star)));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		rootGrid.RowDefinitions.Add(new RowDefinition(new GridLength(0.6, GridUnitType.Star)));
		Grid.SetRow((BindableObject)map, 0);
		Grid.SetColumn((BindableObject)map, 0);
		Grid.SetRowSpan((BindableObject)map, 1);
		Grid.SetRow((BindableObject)buttonsGrid, 1);
		Grid.SetColumn((BindableObject)buttonsGrid, 0);
		Grid.SetRow((BindableObject)gridProgressSlider, 2);
		Grid.SetColumn((BindableObject)gridProgressSlider, 0);
		Grid.SetRow((BindableObject)chart, 3);
		Grid.SetColumn((BindableObject)chart, 0);
		Grid.SetRow((BindableObject)cv, 3);
		Grid.SetColumn((BindableObject)cv, 0);
		Grid.SetRow((BindableObject)activityFrame, 0);
		Grid.SetColumn((BindableObject)activityFrame, 0);
		Grid.SetRowSpan((BindableObject)activityFrame, 4);
		Grid.SetColumnSpan((BindableObject)activityFrame, 1);
		expandButton.IsVisible = true;
		gridProgressSlider.IsVisible = true;
		collapseButton.IsVisible = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("map")]
	[MemberNotNull("buttonsGrid")]
	[MemberNotNull("btnPlay")]
	[MemberNotNull("btnPause")]
	[MemberNotNull("btnStepPrev")]
	[MemberNotNull("btnStepNext")]
	[MemberNotNull("lbSpeed")]
	[MemberNotNull("collapseButton")]
	[MemberNotNull("expandButton")]
	[MemberNotNull("zoomModeButton")]
	[MemberNotNull("gridProgressSlider")]
	[MemberNotNull("lbStartTime")]
	[MemberNotNull("slider")]
	[MemberNotNull("lbFinishTime")]
	[MemberNotNull("chart")]
	[MemberNotNull("leftAxis")]
	[MemberNotNull("rightAxis")]
	[MemberNotNull("xaxis")]
	[MemberNotNull("legend")]
	[MemberNotNull("zoomPanBehave")]
	[MemberNotNull("cv")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		UnitsToStringConverter value = new UnitsToStringConverter();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		DataTemplate dataTemplate3 = new DataTemplate();
		Microsoft.Maui.Controls.Maps.Map map = new Microsoft.Maui.Controls.Maps.Map();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		IconTintButton iconTintButton = new IconTintButton();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		IconTintButton iconTintButton2 = new IconTintButton();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		IconTintButton iconTintButton3 = new IconTintButton();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		IconTintButton iconTintButton4 = new IconTintButton();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		IconTintButton iconTintButton5 = new IconTintButton();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		IconTintButton iconTintButton6 = new IconTintButton();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		IconTintButton iconTintButton7 = new IconTintButton();
		Grid grid = new Grid();
		Label label2 = new Label();
		Slider slider = new Slider();
		Label label3 = new Label();
		Grid grid2 = new Grid();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle2 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle2 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension14 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle3 = new ChartLineStyle();
		NumericalAxis numericalAxis = new NumericalAxis();
		double num = double.MaxValue;
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension15 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle2 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension16 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle4 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension17 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle5 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension18 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle3 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension19 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle4 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension20 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle6 = new ChartLineStyle();
		NumericalAxis numericalAxis2 = new NumericalAxis();
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension21 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle7 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension22 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle3 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension23 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle8 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension24 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle9 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension25 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle5 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension26 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle6 = new ChartAxisTickStyle();
		NumericalAxis numericalAxis3 = new NumericalAxis();
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension27 = new AppThemeBindingExtension();
		ChartLegendLabelStyle chartLegendLabelStyle = new ChartLegendLabelStyle();
		ChartLegend chartLegend = new ChartLegend();
		ChartZoomPanBehavior chartZoomPanBehavior = new ChartZoomPanBehavior();
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension28 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle10 = new ChartLineStyle();
		ChartTrackballBehavior chartTrackballBehavior = new ChartTrackballBehavior();
		SfCartesianChart sfCartesianChart = new SfCartesianChart();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid3 = new Grid();
		DataRecorderMapWithChartPage dataRecorderMapWithChartPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderMapWithChartPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderMapWithChartPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dataRecorderMapWithChartPage);
		if (dataRecorderMapWithChartPage.StyleId == null)
		{
			dataRecorderMapWithChartPage.StyleId = "page";
		}
		grid3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid3);
		if (grid3.StyleId == null)
		{
			grid3.StyleId = "rootGrid";
		}
		map.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("map", (object)map);
		if (map.StyleId == null)
		{
			map.StyleId = "map";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("buttonsGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "buttonsGrid";
		}
		iconTintButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPlay", (object)iconTintButton);
		if (iconTintButton.StyleId == null)
		{
			iconTintButton.StyleId = "btnPlay";
		}
		iconTintButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPause", (object)iconTintButton2);
		if (iconTintButton2.StyleId == null)
		{
			iconTintButton2.StyleId = "btnPause";
		}
		iconTintButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnStepPrev", (object)iconTintButton3);
		if (iconTintButton3.StyleId == null)
		{
			iconTintButton3.StyleId = "btnStepPrev";
		}
		iconTintButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnStepNext", (object)iconTintButton4);
		if (iconTintButton4.StyleId == null)
		{
			iconTintButton4.StyleId = "btnStepNext";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbSpeed", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbSpeed";
		}
		iconTintButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collapseButton", (object)iconTintButton5);
		if (iconTintButton5.StyleId == null)
		{
			iconTintButton5.StyleId = "collapseButton";
		}
		iconTintButton6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("expandButton", (object)iconTintButton6);
		if (iconTintButton6.StyleId == null)
		{
			iconTintButton6.StyleId = "expandButton";
		}
		iconTintButton7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("zoomModeButton", (object)iconTintButton7);
		if (iconTintButton7.StyleId == null)
		{
			iconTintButton7.StyleId = "zoomModeButton";
		}
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridProgressSlider", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "gridProgressSlider";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbStartTime", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "lbStartTime";
		}
		slider.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("slider", (object)slider);
		if (slider.StyleId == null)
		{
			slider.StyleId = "slider";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbFinishTime", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "lbFinishTime";
		}
		sfCartesianChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart", (object)sfCartesianChart);
		if (sfCartesianChart.StyleId == null)
		{
			sfCartesianChart.StyleId = "chart";
		}
		numericalAxis.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("leftAxis", (object)numericalAxis);
		if (numericalAxis.StyleId == null)
		{
			numericalAxis.StyleId = "leftAxis";
		}
		chartAxisLabelStyle.transientNamescope = nameScope;
		chartLineStyle.transientNamescope = nameScope;
		chartLineStyle2.transientNamescope = nameScope;
		chartAxisTickStyle.transientNamescope = nameScope;
		chartAxisTickStyle2.transientNamescope = nameScope;
		chartLineStyle3.transientNamescope = nameScope;
		numericalAxis2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rightAxis", (object)numericalAxis2);
		if (numericalAxis2.StyleId == null)
		{
			numericalAxis2.StyleId = "rightAxis";
		}
		chartAxisLabelStyle2.transientNamescope = nameScope;
		chartLineStyle4.transientNamescope = nameScope;
		chartLineStyle5.transientNamescope = nameScope;
		chartAxisTickStyle3.transientNamescope = nameScope;
		chartAxisTickStyle4.transientNamescope = nameScope;
		chartLineStyle6.transientNamescope = nameScope;
		numericalAxis3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("xaxis", (object)numericalAxis3);
		if (numericalAxis3.StyleId == null)
		{
			numericalAxis3.StyleId = "xaxis";
		}
		chartLineStyle7.transientNamescope = nameScope;
		chartAxisLabelStyle3.transientNamescope = nameScope;
		chartLineStyle8.transientNamescope = nameScope;
		chartLineStyle9.transientNamescope = nameScope;
		chartAxisTickStyle5.transientNamescope = nameScope;
		chartAxisTickStyle6.transientNamescope = nameScope;
		chartLegend.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("legend", (object)chartLegend);
		if (chartLegend.StyleId == null)
		{
			chartLegend.StyleId = "legend";
		}
		chartLegendLabelStyle.transientNamescope = nameScope;
		chartZoomPanBehavior.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("zoomPanBehave", (object)chartZoomPanBehavior);
		if (chartZoomPanBehavior.StyleId == null)
		{
			chartZoomPanBehavior.StyleId = "zoomPanBehave";
		}
		chartTrackballBehavior.transientNamescope = nameScope;
		chartLineStyle10.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = dataRecorderMapWithChartPage;
		rootGrid = grid3;
		this.map = map;
		buttonsGrid = grid;
		btnPlay = iconTintButton;
		btnPause = iconTintButton2;
		btnStepPrev = iconTintButton3;
		btnStepNext = iconTintButton4;
		lbSpeed = label;
		collapseButton = iconTintButton5;
		expandButton = iconTintButton6;
		zoomModeButton = iconTintButton7;
		gridProgressSlider = grid2;
		lbStartTime = label2;
		this.slider = slider;
		lbFinishTime = label3;
		chart = sfCartesianChart;
		leftAxis = numericalAxis;
		rightAxis = numericalAxis2;
		xaxis = numericalAxis3;
		legend = chartLegend;
		zoomPanBehave = chartZoomPanBehavior;
		cv = collectionView;
		this.activityFrame = activityFrame;
		dataRecorderMapWithChartPage.SetValue(Page.PaddingProperty, new Thickness(3.0, 0.0));
		dataRecorderMapWithChartPage.SizeChanged += dataRecorderMapWithChartPage.page_SizeChanged;
		dataRecorderMapWithChartPage.Resources.Add("UnitsToStringConverter", value);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope;
		NameScope _scope116 = nameScope;
		NameScope _scope117 = nameScope;
		NameScope _scope118 = nameScope;
		NameScope _scope119 = nameScope;
		NameScope _scope120 = nameScope;
		NameScope _scope121 = nameScope;
		NameScope _scope122 = nameScope;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		NameScope _scope161 = nameScope;
		NameScope _scope162 = nameScope;
		NameScope _scope163 = nameScope;
		NameScope _scope164 = nameScope;
		NameScope _scope165 = nameScope;
		NameScope _scope166 = nameScope;
		NameScope _scope167 = nameScope;
		NameScope _scope168 = nameScope;
		NameScope _scope169 = nameScope;
		NameScope _scope170 = nameScope;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope;
		NameScope _scope175 = nameScope;
		NameScope _scope176 = nameScope;
		NameScope _scope177 = nameScope;
		NameScope _scope178 = nameScope;
		NameScope _scope179 = nameScope;
		NameScope _scope180 = nameScope;
		NameScope _scope181 = nameScope;
		NameScope _scope182 = nameScope;
		NameScope _scope183 = nameScope;
		NameScope _scope184 = nameScope;
		NameScope _scope185 = nameScope;
		NameScope _scope186 = nameScope;
		NameScope _scope187 = nameScope;
		NameScope _scope188 = nameScope;
		NameScope _scope189 = nameScope;
		NameScope _scope190 = nameScope;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope;
		NameScope _scope194 = nameScope;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope;
		NameScope _scope197 = nameScope;
		NameScope _scope198 = nameScope;
		NameScope _scope199 = nameScope;
		NameScope _scope200 = nameScope;
		NameScope _scope201 = nameScope;
		NameScope _scope202 = nameScope;
		NameScope _scope203 = nameScope;
		NameScope _scope204 = nameScope;
		NameScope _scope205 = nameScope;
		NameScope _scope206 = nameScope;
		NameScope _scope207 = nameScope;
		NameScope _scope208 = nameScope;
		NameScope _scope209 = nameScope;
		NameScope _scope210 = nameScope;
		NameScope _scope211 = nameScope;
		NameScope _scope212 = nameScope;
		NameScope _scope213 = nameScope;
		NameScope _scope214 = nameScope;
		NameScope _scope215 = nameScope;
		NameScope _scope216 = nameScope;
		NameScope _scope217 = nameScope;
		NameScope _scope218 = nameScope;
		NameScope _scope219 = nameScope;
		NameScope _scope220 = nameScope;
		NameScope _scope221 = nameScope;
		NameScope _scope222 = nameScope;
		NameScope _scope223 = nameScope;
		NameScope _scope224 = nameScope;
		NameScope _scope225 = nameScope;
		NameScope _scope226 = nameScope;
		NameScope _scope227 = nameScope;
		NameScope _scope228 = nameScope;
		NameScope _scope229 = nameScope;
		NameScope _scope230 = nameScope;
		NameScope _scope231 = nameScope;
		NameScope _scope232 = nameScope;
		NameScope _scope233 = nameScope;
		NameScope _scope234 = nameScope;
		NameScope _scope235 = nameScope;
		NameScope _scope236 = nameScope;
		NameScope _scope237 = nameScope;
		NameScope _scope238 = nameScope;
		NameScope _scope239 = nameScope;
		NameScope _scope240 = nameScope;
		NameScope _scope241 = nameScope;
		NameScope _scope242 = nameScope;
		NameScope _scope243 = nameScope;
		NameScope _scope244 = nameScope;
		NameScope _scope245 = nameScope;
		NameScope _scope246 = nameScope;
		NameScope _scope247 = nameScope;
		NameScope _scope248 = nameScope;
		NameScope _scope249 = nameScope;
		NameScope _scope250 = nameScope;
		NameScope _scope251 = nameScope;
		NameScope _scope252 = nameScope;
		NameScope _scope253 = nameScope;
		NameScope _scope254 = nameScope;
		NameScope _scope255 = nameScope;
		NameScope _scope256 = nameScope;
		NameScope _scope257 = nameScope;
		NameScope _scope258 = nameScope;
		NameScope _scope259 = nameScope;
		NameScope _scope260 = nameScope;
		NameScope _scope261 = nameScope;
		NameScope _scope262 = nameScope;
		NameScope _scope263 = nameScope;
		NameScope _scope264 = nameScope;
		NameScope _scope265 = nameScope;
		NameScope _scope266 = nameScope;
		NameScope _scope267 = nameScope;
		NameScope _scope268 = nameScope;
		NameScope _scope269 = nameScope;
		NameScope _scope270 = nameScope;
		NameScope _scope271 = nameScope;
		NameScope _scope272 = nameScope;
		NameScope _scope273 = nameScope;
		NameScope _scope274 = nameScope;
		NameScope _scope275 = nameScope;
		NameScope _scope276 = nameScope;
		NameScope _scope277 = nameScope;
		NameScope _scope278 = nameScope;
		NameScope _scope279 = nameScope;
		NameScope _scope280 = nameScope;
		NameScope _scope281 = nameScope;
		NameScope _scope282 = nameScope;
		NameScope _scope283 = nameScope;
		NameScope _scope284 = nameScope;
		NameScope _scope285 = nameScope;
		NameScope _scope286 = nameScope;
		NameScope _scope287 = nameScope;
		NameScope _scope288 = nameScope;
		NameScope _scope289 = nameScope;
		NameScope _scope290 = nameScope;
		NameScope _scope291 = nameScope;
		NameScope _scope292 = nameScope;
		NameScope _scope293 = nameScope;
		NameScope _scope294 = nameScope;
		NameScope _scope295 = nameScope;
		NameScope _scope296 = nameScope;
		NameScope _scope297 = nameScope;
		NameScope _scope298 = nameScope;
		NameScope _scope299 = nameScope;
		NameScope _scope300 = nameScope;
		NameScope _scope301 = nameScope;
		NameScope _scope302 = nameScope;
		NameScope _scope303 = nameScope;
		NameScope _scope304 = nameScope;
		NameScope _scope305 = nameScope;
		NameScope _scope306 = nameScope;
		NameScope _scope307 = nameScope;
		NameScope _scope308 = nameScope;
		NameScope _scope309 = nameScope;
		NameScope _scope310 = nameScope;
		NameScope _scope311 = nameScope;
		NameScope _scope312 = nameScope;
		NameScope _scope313 = nameScope;
		NameScope _scope314 = nameScope;
		NameScope _scope315 = nameScope;
		NameScope _scope316 = nameScope;
		NameScope _scope317 = nameScope;
		NameScope _scope318 = nameScope;
		NameScope _scope319 = nameScope;
		NameScope _scope320 = nameScope;
		NameScope _scope321 = nameScope;
		NameScope _scope322 = nameScope;
		NameScope _scope323 = nameScope;
		NameScope _scope324 = nameScope;
		NameScope _scope325 = nameScope;
		NameScope _scope326 = nameScope;
		NameScope _scope327 = nameScope;
		NameScope _scope328 = nameScope;
		NameScope _scope329 = nameScope;
		NameScope _scope330 = nameScope;
		NameScope _scope331 = nameScope;
		NameScope _scope332 = nameScope;
		NameScope _scope333 = nameScope;
		NameScope _scope334 = nameScope;
		NameScope _scope335 = nameScope;
		NameScope _scope336 = nameScope;
		NameScope _scope337 = nameScope;
		NameScope _scope338 = nameScope;
		NameScope _scope339 = nameScope;
		NameScope _scope340 = nameScope;
		NameScope _scope341 = nameScope;
		NameScope _scope342 = nameScope;
		NameScope _scope343 = nameScope;
		NameScope _scope344 = nameScope;
		NameScope _scope345 = nameScope;
		NameScope _scope346 = nameScope;
		NameScope _scope347 = nameScope;
		NameScope _scope348 = nameScope;
		NameScope _scope349 = nameScope;
		NameScope _scope350 = nameScope;
		NameScope _scope351 = nameScope;
		NameScope _scope352 = nameScope;
		NameScope _scope353 = nameScope;
		NameScope _scope354 = nameScope;
		NameScope _scope355 = nameScope;
		NameScope _scope356 = nameScope;
		NameScope _scope357 = nameScope;
		NameScope _scope358 = nameScope;
		NameScope _scope359 = nameScope;
		NameScope _scope360 = nameScope;
		NameScope _scope361 = nameScope;
		NameScope _scope362 = nameScope;
		NameScope _scope363 = nameScope;
		NameScope _scope364 = nameScope;
		NameScope _scope365 = nameScope;
		NameScope _scope366 = nameScope;
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = dataRecorderMapWithChartPage;
		object[] parentValues = array;
		DataRecorderMapWithChartPage root = dataRecorderMapWithChartPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			NameScope nameScope72 = _scope70;
			NameScope nameScope73 = _scope71;
			NameScope nameScope74 = _scope72;
			NameScope nameScope75 = _scope73;
			NameScope nameScope76 = _scope74;
			NameScope nameScope77 = _scope75;
			NameScope nameScope78 = _scope76;
			NameScope nameScope79 = _scope77;
			NameScope nameScope80 = _scope78;
			NameScope nameScope81 = _scope79;
			NameScope nameScope82 = _scope80;
			NameScope nameScope83 = _scope81;
			NameScope nameScope84 = _scope82;
			NameScope nameScope85 = _scope83;
			NameScope nameScope86 = _scope84;
			NameScope nameScope87 = _scope85;
			NameScope nameScope88 = _scope86;
			NameScope nameScope89 = _scope87;
			NameScope nameScope90 = _scope88;
			NameScope nameScope91 = _scope89;
			NameScope nameScope92 = _scope90;
			NameScope nameScope93 = _scope91;
			NameScope nameScope94 = _scope92;
			NameScope nameScope95 = _scope93;
			NameScope nameScope96 = _scope94;
			NameScope nameScope97 = _scope95;
			NameScope nameScope98 = _scope96;
			NameScope nameScope99 = _scope97;
			NameScope nameScope100 = _scope98;
			NameScope nameScope101 = _scope99;
			NameScope nameScope102 = _scope100;
			NameScope nameScope103 = _scope101;
			NameScope nameScope104 = _scope102;
			NameScope nameScope105 = _scope103;
			NameScope nameScope106 = _scope104;
			NameScope nameScope107 = _scope105;
			NameScope nameScope108 = _scope106;
			NameScope nameScope109 = _scope107;
			NameScope nameScope110 = _scope108;
			NameScope nameScope111 = _scope109;
			NameScope nameScope112 = _scope110;
			NameScope nameScope113 = _scope111;
			NameScope nameScope114 = _scope112;
			NameScope nameScope115 = _scope113;
			NameScope nameScope116 = _scope114;
			NameScope nameScope117 = _scope115;
			NameScope nameScope118 = _scope116;
			NameScope nameScope119 = _scope117;
			NameScope nameScope120 = _scope118;
			NameScope nameScope121 = _scope119;
			NameScope nameScope122 = _scope120;
			NameScope nameScope123 = _scope121;
			NameScope nameScope124 = _scope122;
			NameScope nameScope125 = _scope123;
			NameScope nameScope126 = _scope124;
			NameScope nameScope127 = _scope125;
			NameScope nameScope128 = _scope126;
			NameScope nameScope129 = _scope127;
			NameScope nameScope130 = _scope128;
			NameScope nameScope131 = _scope129;
			NameScope nameScope132 = _scope130;
			NameScope nameScope133 = _scope131;
			NameScope nameScope134 = _scope132;
			NameScope nameScope135 = _scope133;
			NameScope nameScope136 = _scope134;
			NameScope nameScope137 = _scope135;
			NameScope nameScope138 = _scope136;
			NameScope nameScope139 = _scope137;
			NameScope nameScope140 = _scope138;
			NameScope nameScope141 = _scope139;
			NameScope nameScope142 = _scope140;
			NameScope nameScope143 = _scope141;
			NameScope nameScope144 = _scope142;
			NameScope nameScope145 = _scope143;
			NameScope nameScope146 = _scope144;
			NameScope nameScope147 = _scope145;
			NameScope nameScope148 = _scope146;
			NameScope nameScope149 = _scope147;
			NameScope nameScope150 = _scope148;
			NameScope nameScope151 = _scope149;
			NameScope nameScope152 = _scope150;
			NameScope nameScope153 = _scope151;
			NameScope nameScope154 = _scope152;
			NameScope nameScope155 = _scope153;
			NameScope nameScope156 = _scope154;
			NameScope nameScope157 = _scope155;
			NameScope nameScope158 = _scope156;
			NameScope nameScope159 = _scope157;
			NameScope nameScope160 = _scope158;
			NameScope nameScope161 = _scope159;
			NameScope nameScope162 = _scope160;
			NameScope nameScope163 = _scope161;
			NameScope nameScope164 = _scope162;
			NameScope nameScope165 = _scope163;
			NameScope nameScope166 = _scope164;
			NameScope nameScope167 = _scope165;
			NameScope nameScope168 = _scope166;
			NameScope nameScope169 = _scope167;
			NameScope nameScope170 = _scope168;
			NameScope nameScope171 = _scope169;
			NameScope nameScope172 = _scope170;
			NameScope nameScope173 = _scope171;
			NameScope nameScope174 = _scope172;
			NameScope nameScope175 = _scope173;
			NameScope nameScope176 = _scope174;
			NameScope nameScope177 = _scope175;
			NameScope nameScope178 = _scope176;
			NameScope nameScope179 = _scope177;
			NameScope nameScope180 = _scope178;
			NameScope nameScope181 = _scope179;
			NameScope nameScope182 = _scope180;
			NameScope nameScope183 = _scope181;
			NameScope nameScope184 = _scope182;
			NameScope nameScope185 = _scope183;
			NameScope nameScope186 = _scope184;
			NameScope nameScope187 = _scope185;
			NameScope nameScope188 = _scope186;
			NameScope nameScope189 = _scope187;
			NameScope nameScope190 = _scope188;
			NameScope nameScope191 = _scope189;
			NameScope nameScope192 = _scope190;
			NameScope nameScope193 = _scope191;
			NameScope nameScope194 = _scope192;
			NameScope nameScope195 = _scope193;
			NameScope nameScope196 = _scope194;
			NameScope nameScope197 = _scope195;
			NameScope nameScope198 = _scope196;
			NameScope nameScope199 = _scope197;
			NameScope nameScope200 = _scope198;
			NameScope nameScope201 = _scope199;
			NameScope nameScope202 = _scope200;
			NameScope nameScope203 = _scope201;
			NameScope nameScope204 = _scope202;
			NameScope nameScope205 = _scope203;
			NameScope nameScope206 = _scope204;
			NameScope nameScope207 = _scope205;
			NameScope nameScope208 = _scope206;
			NameScope nameScope209 = _scope207;
			NameScope nameScope210 = _scope208;
			NameScope nameScope211 = _scope209;
			NameScope nameScope212 = _scope210;
			NameScope nameScope213 = _scope211;
			NameScope nameScope214 = _scope212;
			NameScope nameScope215 = _scope213;
			NameScope nameScope216 = _scope214;
			NameScope nameScope217 = _scope215;
			NameScope nameScope218 = _scope216;
			NameScope nameScope219 = _scope217;
			NameScope nameScope220 = _scope218;
			NameScope nameScope221 = _scope219;
			NameScope nameScope222 = _scope220;
			NameScope nameScope223 = _scope221;
			NameScope nameScope224 = _scope222;
			NameScope nameScope225 = _scope223;
			NameScope nameScope226 = _scope224;
			NameScope nameScope227 = _scope225;
			NameScope nameScope228 = _scope226;
			NameScope nameScope229 = _scope227;
			NameScope nameScope230 = _scope228;
			NameScope nameScope231 = _scope229;
			NameScope nameScope232 = _scope230;
			NameScope nameScope233 = _scope231;
			NameScope nameScope234 = _scope232;
			NameScope nameScope235 = _scope233;
			NameScope nameScope236 = _scope234;
			NameScope nameScope237 = _scope235;
			NameScope nameScope238 = _scope236;
			NameScope nameScope239 = _scope237;
			NameScope nameScope240 = _scope238;
			NameScope nameScope241 = _scope239;
			NameScope nameScope242 = _scope240;
			NameScope nameScope243 = _scope241;
			NameScope nameScope244 = _scope242;
			NameScope nameScope245 = _scope243;
			NameScope nameScope246 = _scope244;
			NameScope nameScope247 = _scope245;
			NameScope nameScope248 = _scope246;
			NameScope nameScope249 = _scope247;
			NameScope nameScope250 = _scope248;
			NameScope nameScope251 = _scope249;
			NameScope nameScope252 = _scope250;
			NameScope nameScope253 = _scope251;
			NameScope nameScope254 = _scope252;
			NameScope nameScope255 = _scope253;
			NameScope nameScope256 = _scope254;
			NameScope nameScope257 = _scope255;
			NameScope nameScope258 = _scope256;
			NameScope nameScope259 = _scope257;
			NameScope nameScope260 = _scope258;
			NameScope nameScope261 = _scope259;
			NameScope nameScope262 = _scope260;
			NameScope nameScope263 = _scope261;
			NameScope nameScope264 = _scope262;
			NameScope nameScope265 = _scope263;
			NameScope nameScope266 = _scope264;
			NameScope nameScope267 = _scope265;
			NameScope nameScope268 = _scope266;
			NameScope nameScope269 = _scope267;
			NameScope nameScope270 = _scope268;
			NameScope nameScope271 = _scope269;
			NameScope nameScope272 = _scope270;
			NameScope nameScope273 = _scope271;
			NameScope nameScope274 = _scope272;
			NameScope nameScope275 = _scope273;
			NameScope nameScope276 = _scope274;
			NameScope nameScope277 = _scope275;
			NameScope nameScope278 = _scope276;
			NameScope nameScope279 = _scope277;
			NameScope nameScope280 = _scope278;
			NameScope nameScope281 = _scope279;
			NameScope nameScope282 = _scope280;
			NameScope nameScope283 = _scope281;
			NameScope nameScope284 = _scope282;
			NameScope nameScope285 = _scope283;
			NameScope nameScope286 = _scope284;
			NameScope nameScope287 = _scope285;
			NameScope nameScope288 = _scope286;
			NameScope nameScope289 = _scope287;
			NameScope nameScope290 = _scope288;
			NameScope nameScope291 = _scope289;
			NameScope nameScope292 = _scope290;
			NameScope nameScope293 = _scope291;
			NameScope nameScope294 = _scope292;
			NameScope nameScope295 = _scope293;
			NameScope nameScope296 = _scope294;
			NameScope nameScope297 = _scope295;
			NameScope nameScope298 = _scope296;
			NameScope nameScope299 = _scope297;
			NameScope nameScope300 = _scope298;
			NameScope nameScope301 = _scope299;
			NameScope nameScope302 = _scope300;
			NameScope nameScope303 = _scope301;
			NameScope nameScope304 = _scope302;
			NameScope nameScope305 = _scope303;
			NameScope nameScope306 = _scope304;
			NameScope nameScope307 = _scope305;
			NameScope nameScope308 = _scope306;
			NameScope nameScope309 = _scope307;
			NameScope nameScope310 = _scope308;
			NameScope nameScope311 = _scope309;
			NameScope nameScope312 = _scope310;
			NameScope nameScope313 = _scope311;
			NameScope nameScope314 = _scope312;
			NameScope nameScope315 = _scope313;
			NameScope nameScope316 = _scope314;
			NameScope nameScope317 = _scope315;
			NameScope nameScope318 = _scope316;
			NameScope nameScope319 = _scope317;
			NameScope nameScope320 = _scope318;
			NameScope nameScope321 = _scope319;
			NameScope nameScope322 = _scope320;
			NameScope nameScope323 = _scope321;
			NameScope nameScope324 = _scope322;
			NameScope nameScope325 = _scope323;
			NameScope nameScope326 = _scope324;
			NameScope nameScope327 = _scope325;
			NameScope nameScope328 = _scope326;
			NameScope nameScope329 = _scope327;
			NameScope nameScope330 = _scope328;
			NameScope nameScope331 = _scope329;
			NameScope nameScope332 = _scope330;
			NameScope nameScope333 = _scope331;
			NameScope nameScope334 = _scope332;
			NameScope nameScope335 = _scope333;
			NameScope nameScope336 = _scope334;
			NameScope nameScope337 = _scope335;
			NameScope nameScope338 = _scope336;
			NameScope nameScope339 = _scope337;
			NameScope nameScope340 = _scope338;
			NameScope nameScope341 = _scope339;
			NameScope nameScope342 = _scope340;
			NameScope nameScope343 = _scope341;
			NameScope nameScope344 = _scope342;
			NameScope nameScope345 = _scope343;
			NameScope nameScope346 = _scope344;
			NameScope nameScope347 = _scope345;
			NameScope nameScope348 = _scope346;
			NameScope nameScope349 = _scope347;
			NameScope nameScope350 = _scope348;
			NameScope nameScope351 = _scope349;
			NameScope nameScope352 = _scope350;
			NameScope nameScope353 = _scope351;
			NameScope nameScope354 = _scope352;
			NameScope nameScope355 = _scope353;
			NameScope nameScope356 = _scope354;
			NameScope nameScope357 = _scope355;
			NameScope nameScope358 = _scope356;
			NameScope nameScope359 = _scope357;
			NameScope nameScope360 = _scope358;
			NameScope nameScope361 = _scope359;
			NameScope nameScope362 = _scope360;
			NameScope nameScope363 = _scope361;
			NameScope nameScope364 = _scope362;
			NameScope nameScope365 = _scope363;
			NameScope nameScope366 = _scope364;
			NameScope nameScope367 = _scope365;
			NameScope nameScope368 = _scope366;
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label4 = new Label();
			Border border = new Border();
			NameScope value2 = new NameScope();
			NameScope.SetNameScope(border, value2);
			label4.transientNamescope = value2;
			formattedString.transientNamescope = value2;
			span.transientNamescope = value2;
			span2.transientNamescope = value2;
			span3.transientNamescope = value2;
			border.SetValue(View.MarginProperty, new Thickness(0.0));
			border.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension2.Path = "Series.Fill";
			XamlServiceProvider xamlServiceProvider91 = new XamlServiceProvider();
			Type? typeFromHandle63 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider91.Add(typeFromHandle63, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding30 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider91);
			border.SetBinding(VisualElement.BackgroundProperty, binding30);
			label4.SetValue(Label.FontSizeProperty, 12.0);
			label4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			bindingExtension3.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider92 = new XamlServiceProvider();
			Type? typeFromHandle64 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider92.Add(typeFromHandle64, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider92);
			label4.SetBinding(Label.TextProperty, binding31);
			label4.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension4.Path = "Series.Label";
			XamlServiceProvider xamlServiceProvider93 = new XamlServiceProvider();
			Type? typeFromHandle65 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider93.Add(typeFromHandle65, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding32 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider93);
			span.SetBinding(Span.TextProperty, binding32);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			bindingExtension5.StringFormat = "{0:0.####}";
			bindingExtension5.Path = "DataItem.Value";
			XamlServiceProvider xamlServiceProvider94 = new XamlServiceProvider();
			Type? typeFromHandle66 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
			xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver5.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver5.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider94.Add(typeFromHandle66, new XamlTypeResolver(xmlNamespaceResolver5, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase binding33 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider94);
			span3.SetBinding(Span.TextProperty, binding33);
			formattedString.Spans.Add(span3);
			label4.SetValue(Label.FormattedTextProperty, formattedString);
			border.SetValue(Border.ContentProperty, label4);
			return border;
		};
		dataRecorderMapWithChartPage.Resources.Add("trackballLabelTemplate", dataTemplate);
		NameScope _scope367 = nameScope;
		NameScope _scope368 = nameScope;
		NameScope _scope369 = nameScope;
		NameScope _scope370 = nameScope;
		NameScope _scope371 = nameScope;
		NameScope _scope372 = nameScope;
		NameScope _scope373 = nameScope;
		NameScope _scope374 = nameScope;
		NameScope _scope375 = nameScope;
		NameScope _scope376 = nameScope;
		NameScope _scope377 = nameScope;
		NameScope _scope378 = nameScope;
		NameScope _scope379 = nameScope;
		NameScope _scope380 = nameScope;
		NameScope _scope381 = nameScope;
		NameScope _scope382 = nameScope;
		NameScope _scope383 = nameScope;
		NameScope _scope384 = nameScope;
		NameScope _scope385 = nameScope;
		NameScope _scope386 = nameScope;
		NameScope _scope387 = nameScope;
		NameScope _scope388 = nameScope;
		NameScope _scope389 = nameScope;
		NameScope _scope390 = nameScope;
		NameScope _scope391 = nameScope;
		NameScope _scope392 = nameScope;
		NameScope _scope393 = nameScope;
		NameScope _scope394 = nameScope;
		NameScope _scope395 = nameScope;
		NameScope _scope396 = nameScope;
		NameScope _scope397 = nameScope;
		NameScope _scope398 = nameScope;
		NameScope _scope399 = nameScope;
		NameScope _scope400 = nameScope;
		NameScope _scope401 = nameScope;
		NameScope _scope402 = nameScope;
		NameScope _scope403 = nameScope;
		NameScope _scope404 = nameScope;
		NameScope _scope405 = nameScope;
		NameScope _scope406 = nameScope;
		NameScope _scope407 = nameScope;
		NameScope _scope408 = nameScope;
		NameScope _scope409 = nameScope;
		NameScope _scope410 = nameScope;
		NameScope _scope411 = nameScope;
		NameScope _scope412 = nameScope;
		NameScope _scope413 = nameScope;
		NameScope _scope414 = nameScope;
		NameScope _scope415 = nameScope;
		NameScope _scope416 = nameScope;
		NameScope _scope417 = nameScope;
		NameScope _scope418 = nameScope;
		NameScope _scope419 = nameScope;
		NameScope _scope420 = nameScope;
		NameScope _scope421 = nameScope;
		NameScope _scope422 = nameScope;
		NameScope _scope423 = nameScope;
		NameScope _scope424 = nameScope;
		NameScope _scope425 = nameScope;
		NameScope _scope426 = nameScope;
		NameScope _scope427 = nameScope;
		NameScope _scope428 = nameScope;
		NameScope _scope429 = nameScope;
		NameScope _scope430 = nameScope;
		NameScope _scope431 = nameScope;
		NameScope _scope432 = nameScope;
		NameScope _scope433 = nameScope;
		NameScope _scope434 = nameScope;
		NameScope _scope435 = nameScope;
		NameScope _scope436 = nameScope;
		NameScope _scope437 = nameScope;
		NameScope _scope438 = nameScope;
		NameScope _scope439 = nameScope;
		NameScope _scope440 = nameScope;
		NameScope _scope441 = nameScope;
		NameScope _scope442 = nameScope;
		NameScope _scope443 = nameScope;
		NameScope _scope444 = nameScope;
		NameScope _scope445 = nameScope;
		NameScope _scope446 = nameScope;
		NameScope _scope447 = nameScope;
		NameScope _scope448 = nameScope;
		NameScope _scope449 = nameScope;
		NameScope _scope450 = nameScope;
		NameScope _scope451 = nameScope;
		NameScope _scope452 = nameScope;
		NameScope _scope453 = nameScope;
		NameScope _scope454 = nameScope;
		NameScope _scope455 = nameScope;
		NameScope _scope456 = nameScope;
		NameScope _scope457 = nameScope;
		NameScope _scope458 = nameScope;
		NameScope _scope459 = nameScope;
		NameScope _scope460 = nameScope;
		NameScope _scope461 = nameScope;
		NameScope _scope462 = nameScope;
		NameScope _scope463 = nameScope;
		NameScope _scope464 = nameScope;
		NameScope _scope465 = nameScope;
		NameScope _scope466 = nameScope;
		NameScope _scope467 = nameScope;
		NameScope _scope468 = nameScope;
		NameScope _scope469 = nameScope;
		NameScope _scope470 = nameScope;
		NameScope _scope471 = nameScope;
		NameScope _scope472 = nameScope;
		NameScope _scope473 = nameScope;
		NameScope _scope474 = nameScope;
		NameScope _scope475 = nameScope;
		NameScope _scope476 = nameScope;
		NameScope _scope477 = nameScope;
		NameScope _scope478 = nameScope;
		NameScope _scope479 = nameScope;
		NameScope _scope480 = nameScope;
		NameScope _scope481 = nameScope;
		NameScope _scope482 = nameScope;
		NameScope _scope483 = nameScope;
		NameScope _scope484 = nameScope;
		NameScope _scope485 = nameScope;
		NameScope _scope486 = nameScope;
		NameScope _scope487 = nameScope;
		NameScope _scope488 = nameScope;
		NameScope _scope489 = nameScope;
		NameScope _scope490 = nameScope;
		NameScope _scope491 = nameScope;
		NameScope _scope492 = nameScope;
		NameScope _scope493 = nameScope;
		NameScope _scope494 = nameScope;
		NameScope _scope495 = nameScope;
		NameScope _scope496 = nameScope;
		NameScope _scope497 = nameScope;
		NameScope _scope498 = nameScope;
		NameScope _scope499 = nameScope;
		NameScope _scope500 = nameScope;
		NameScope _scope501 = nameScope;
		NameScope _scope502 = nameScope;
		NameScope _scope503 = nameScope;
		NameScope _scope504 = nameScope;
		NameScope _scope505 = nameScope;
		NameScope _scope506 = nameScope;
		NameScope _scope507 = nameScope;
		NameScope _scope508 = nameScope;
		NameScope _scope509 = nameScope;
		NameScope _scope510 = nameScope;
		NameScope _scope511 = nameScope;
		NameScope _scope512 = nameScope;
		NameScope _scope513 = nameScope;
		NameScope _scope514 = nameScope;
		NameScope _scope515 = nameScope;
		NameScope _scope516 = nameScope;
		NameScope _scope517 = nameScope;
		NameScope _scope518 = nameScope;
		NameScope _scope519 = nameScope;
		NameScope _scope520 = nameScope;
		NameScope _scope521 = nameScope;
		NameScope _scope522 = nameScope;
		NameScope _scope523 = nameScope;
		NameScope _scope524 = nameScope;
		NameScope _scope525 = nameScope;
		NameScope _scope526 = nameScope;
		NameScope _scope527 = nameScope;
		NameScope _scope528 = nameScope;
		NameScope _scope529 = nameScope;
		NameScope _scope530 = nameScope;
		NameScope _scope531 = nameScope;
		NameScope _scope532 = nameScope;
		NameScope _scope533 = nameScope;
		NameScope _scope534 = nameScope;
		NameScope _scope535 = nameScope;
		NameScope _scope536 = nameScope;
		NameScope _scope537 = nameScope;
		NameScope _scope538 = nameScope;
		NameScope _scope539 = nameScope;
		NameScope _scope540 = nameScope;
		NameScope _scope541 = nameScope;
		NameScope _scope542 = nameScope;
		NameScope _scope543 = nameScope;
		NameScope _scope544 = nameScope;
		NameScope _scope545 = nameScope;
		NameScope _scope546 = nameScope;
		NameScope _scope547 = nameScope;
		NameScope _scope548 = nameScope;
		NameScope _scope549 = nameScope;
		NameScope _scope550 = nameScope;
		NameScope _scope551 = nameScope;
		NameScope _scope552 = nameScope;
		NameScope _scope553 = nameScope;
		NameScope _scope554 = nameScope;
		NameScope _scope555 = nameScope;
		NameScope _scope556 = nameScope;
		NameScope _scope557 = nameScope;
		NameScope _scope558 = nameScope;
		NameScope _scope559 = nameScope;
		NameScope _scope560 = nameScope;
		NameScope _scope561 = nameScope;
		NameScope _scope562 = nameScope;
		NameScope _scope563 = nameScope;
		NameScope _scope564 = nameScope;
		NameScope _scope565 = nameScope;
		NameScope _scope566 = nameScope;
		NameScope _scope567 = nameScope;
		NameScope _scope568 = nameScope;
		NameScope _scope569 = nameScope;
		NameScope _scope570 = nameScope;
		NameScope _scope571 = nameScope;
		NameScope _scope572 = nameScope;
		NameScope _scope573 = nameScope;
		NameScope _scope574 = nameScope;
		NameScope _scope575 = nameScope;
		NameScope _scope576 = nameScope;
		NameScope _scope577 = nameScope;
		NameScope _scope578 = nameScope;
		NameScope _scope579 = nameScope;
		NameScope _scope580 = nameScope;
		NameScope _scope581 = nameScope;
		NameScope _scope582 = nameScope;
		NameScope _scope583 = nameScope;
		NameScope _scope584 = nameScope;
		NameScope _scope585 = nameScope;
		NameScope _scope586 = nameScope;
		NameScope _scope587 = nameScope;
		NameScope _scope588 = nameScope;
		NameScope _scope589 = nameScope;
		NameScope _scope590 = nameScope;
		NameScope _scope591 = nameScope;
		NameScope _scope592 = nameScope;
		NameScope _scope593 = nameScope;
		NameScope _scope594 = nameScope;
		NameScope _scope595 = nameScope;
		NameScope _scope596 = nameScope;
		NameScope _scope597 = nameScope;
		NameScope _scope598 = nameScope;
		NameScope _scope599 = nameScope;
		NameScope _scope600 = nameScope;
		NameScope _scope601 = nameScope;
		NameScope _scope602 = nameScope;
		NameScope _scope603 = nameScope;
		NameScope _scope604 = nameScope;
		NameScope _scope605 = nameScope;
		NameScope _scope606 = nameScope;
		NameScope _scope607 = nameScope;
		NameScope _scope608 = nameScope;
		NameScope _scope609 = nameScope;
		NameScope _scope610 = nameScope;
		NameScope _scope611 = nameScope;
		NameScope _scope612 = nameScope;
		NameScope _scope613 = nameScope;
		NameScope _scope614 = nameScope;
		NameScope _scope615 = nameScope;
		NameScope _scope616 = nameScope;
		NameScope _scope617 = nameScope;
		NameScope _scope618 = nameScope;
		NameScope _scope619 = nameScope;
		NameScope _scope620 = nameScope;
		NameScope _scope621 = nameScope;
		NameScope _scope622 = nameScope;
		NameScope _scope623 = nameScope;
		NameScope _scope624 = nameScope;
		NameScope _scope625 = nameScope;
		NameScope _scope626 = nameScope;
		NameScope _scope627 = nameScope;
		NameScope _scope628 = nameScope;
		NameScope _scope629 = nameScope;
		NameScope _scope630 = nameScope;
		NameScope _scope631 = nameScope;
		NameScope _scope632 = nameScope;
		NameScope _scope633 = nameScope;
		NameScope _scope634 = nameScope;
		NameScope _scope635 = nameScope;
		NameScope _scope636 = nameScope;
		NameScope _scope637 = nameScope;
		NameScope _scope638 = nameScope;
		NameScope _scope639 = nameScope;
		NameScope _scope640 = nameScope;
		NameScope _scope641 = nameScope;
		NameScope _scope642 = nameScope;
		NameScope _scope643 = nameScope;
		NameScope _scope644 = nameScope;
		NameScope _scope645 = nameScope;
		NameScope _scope646 = nameScope;
		NameScope _scope647 = nameScope;
		NameScope _scope648 = nameScope;
		NameScope _scope649 = nameScope;
		NameScope _scope650 = nameScope;
		NameScope _scope651 = nameScope;
		NameScope _scope652 = nameScope;
		NameScope _scope653 = nameScope;
		NameScope _scope654 = nameScope;
		NameScope _scope655 = nameScope;
		NameScope _scope656 = nameScope;
		NameScope _scope657 = nameScope;
		NameScope _scope658 = nameScope;
		NameScope _scope659 = nameScope;
		NameScope _scope660 = nameScope;
		NameScope _scope661 = nameScope;
		NameScope _scope662 = nameScope;
		NameScope _scope663 = nameScope;
		NameScope _scope664 = nameScope;
		NameScope _scope665 = nameScope;
		NameScope _scope666 = nameScope;
		NameScope _scope667 = nameScope;
		NameScope _scope668 = nameScope;
		NameScope _scope669 = nameScope;
		NameScope _scope670 = nameScope;
		NameScope _scope671 = nameScope;
		NameScope _scope672 = nameScope;
		NameScope _scope673 = nameScope;
		NameScope _scope674 = nameScope;
		NameScope _scope675 = nameScope;
		NameScope _scope676 = nameScope;
		NameScope _scope677 = nameScope;
		NameScope _scope678 = nameScope;
		NameScope _scope679 = nameScope;
		NameScope _scope680 = nameScope;
		NameScope _scope681 = nameScope;
		NameScope _scope682 = nameScope;
		NameScope _scope683 = nameScope;
		NameScope _scope684 = nameScope;
		NameScope _scope685 = nameScope;
		NameScope _scope686 = nameScope;
		NameScope _scope687 = nameScope;
		NameScope _scope688 = nameScope;
		NameScope _scope689 = nameScope;
		NameScope _scope690 = nameScope;
		NameScope _scope691 = nameScope;
		NameScope _scope692 = nameScope;
		NameScope _scope693 = nameScope;
		NameScope _scope694 = nameScope;
		NameScope _scope695 = nameScope;
		NameScope _scope696 = nameScope;
		NameScope _scope697 = nameScope;
		NameScope _scope698 = nameScope;
		NameScope _scope699 = nameScope;
		NameScope _scope700 = nameScope;
		NameScope _scope701 = nameScope;
		NameScope _scope702 = nameScope;
		NameScope _scope703 = nameScope;
		NameScope _scope704 = nameScope;
		NameScope _scope705 = nameScope;
		NameScope _scope706 = nameScope;
		NameScope _scope707 = nameScope;
		NameScope _scope708 = nameScope;
		NameScope _scope709 = nameScope;
		NameScope _scope710 = nameScope;
		NameScope _scope711 = nameScope;
		NameScope _scope712 = nameScope;
		NameScope _scope713 = nameScope;
		NameScope _scope714 = nameScope;
		NameScope _scope715 = nameScope;
		NameScope _scope716 = nameScope;
		NameScope _scope717 = nameScope;
		NameScope _scope718 = nameScope;
		NameScope _scope719 = nameScope;
		NameScope _scope720 = nameScope;
		NameScope _scope721 = nameScope;
		NameScope _scope722 = nameScope;
		NameScope _scope723 = nameScope;
		NameScope _scope724 = nameScope;
		NameScope _scope725 = nameScope;
		NameScope _scope726 = nameScope;
		NameScope _scope727 = nameScope;
		NameScope _scope728 = nameScope;
		NameScope _scope729 = nameScope;
		NameScope _scope730 = nameScope;
		NameScope _scope731 = nameScope;
		NameScope _scope732 = nameScope;
		NameScope _scope733 = nameScope;
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = dataRecorderMapWithChartPage;
		object[] parentValues2 = array2;
		DataRecorderMapWithChartPage root2 = dataRecorderMapWithChartPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope367;
			NameScope nameScope3 = _scope368;
			NameScope nameScope4 = _scope369;
			NameScope nameScope5 = _scope370;
			NameScope nameScope6 = _scope371;
			NameScope nameScope7 = _scope372;
			NameScope nameScope8 = _scope373;
			NameScope nameScope9 = _scope374;
			NameScope nameScope10 = _scope375;
			NameScope nameScope11 = _scope376;
			NameScope nameScope12 = _scope377;
			NameScope nameScope13 = _scope378;
			NameScope nameScope14 = _scope379;
			NameScope nameScope15 = _scope380;
			NameScope nameScope16 = _scope381;
			NameScope nameScope17 = _scope382;
			NameScope nameScope18 = _scope383;
			NameScope nameScope19 = _scope384;
			NameScope nameScope20 = _scope385;
			NameScope nameScope21 = _scope386;
			NameScope nameScope22 = _scope387;
			NameScope nameScope23 = _scope388;
			NameScope nameScope24 = _scope389;
			NameScope nameScope25 = _scope390;
			NameScope nameScope26 = _scope391;
			NameScope nameScope27 = _scope392;
			NameScope nameScope28 = _scope393;
			NameScope nameScope29 = _scope394;
			NameScope nameScope30 = _scope395;
			NameScope nameScope31 = _scope396;
			NameScope nameScope32 = _scope397;
			NameScope nameScope33 = _scope398;
			NameScope nameScope34 = _scope399;
			NameScope nameScope35 = _scope400;
			NameScope nameScope36 = _scope401;
			NameScope nameScope37 = _scope402;
			NameScope nameScope38 = _scope403;
			NameScope nameScope39 = _scope404;
			NameScope nameScope40 = _scope405;
			NameScope nameScope41 = _scope406;
			NameScope nameScope42 = _scope407;
			NameScope nameScope43 = _scope408;
			NameScope nameScope44 = _scope409;
			NameScope nameScope45 = _scope410;
			NameScope nameScope46 = _scope411;
			NameScope nameScope47 = _scope412;
			NameScope nameScope48 = _scope413;
			NameScope nameScope49 = _scope414;
			NameScope nameScope50 = _scope415;
			NameScope nameScope51 = _scope416;
			NameScope nameScope52 = _scope417;
			NameScope nameScope53 = _scope418;
			NameScope nameScope54 = _scope419;
			NameScope nameScope55 = _scope420;
			NameScope nameScope56 = _scope421;
			NameScope nameScope57 = _scope422;
			NameScope nameScope58 = _scope423;
			NameScope nameScope59 = _scope424;
			NameScope nameScope60 = _scope425;
			NameScope nameScope61 = _scope426;
			NameScope nameScope62 = _scope427;
			NameScope nameScope63 = _scope428;
			NameScope nameScope64 = _scope429;
			NameScope nameScope65 = _scope430;
			NameScope nameScope66 = _scope431;
			NameScope nameScope67 = _scope432;
			NameScope nameScope68 = _scope433;
			NameScope nameScope69 = _scope434;
			NameScope nameScope70 = _scope435;
			NameScope nameScope71 = _scope436;
			NameScope nameScope72 = _scope437;
			NameScope nameScope73 = _scope438;
			NameScope nameScope74 = _scope439;
			NameScope nameScope75 = _scope440;
			NameScope nameScope76 = _scope441;
			NameScope nameScope77 = _scope442;
			NameScope nameScope78 = _scope443;
			NameScope nameScope79 = _scope444;
			NameScope nameScope80 = _scope445;
			NameScope nameScope81 = _scope446;
			NameScope nameScope82 = _scope447;
			NameScope nameScope83 = _scope448;
			NameScope nameScope84 = _scope449;
			NameScope nameScope85 = _scope450;
			NameScope nameScope86 = _scope451;
			NameScope nameScope87 = _scope452;
			NameScope nameScope88 = _scope453;
			NameScope nameScope89 = _scope454;
			NameScope nameScope90 = _scope455;
			NameScope nameScope91 = _scope456;
			NameScope nameScope92 = _scope457;
			NameScope nameScope93 = _scope458;
			NameScope nameScope94 = _scope459;
			NameScope nameScope95 = _scope460;
			NameScope nameScope96 = _scope461;
			NameScope nameScope97 = _scope462;
			NameScope nameScope98 = _scope463;
			NameScope nameScope99 = _scope464;
			NameScope nameScope100 = _scope465;
			NameScope nameScope101 = _scope466;
			NameScope nameScope102 = _scope467;
			NameScope nameScope103 = _scope468;
			NameScope nameScope104 = _scope469;
			NameScope nameScope105 = _scope470;
			NameScope nameScope106 = _scope471;
			NameScope nameScope107 = _scope472;
			NameScope nameScope108 = _scope473;
			NameScope nameScope109 = _scope474;
			NameScope nameScope110 = _scope475;
			NameScope nameScope111 = _scope476;
			NameScope nameScope112 = _scope477;
			NameScope nameScope113 = _scope478;
			NameScope nameScope114 = _scope479;
			NameScope nameScope115 = _scope480;
			NameScope nameScope116 = _scope481;
			NameScope nameScope117 = _scope482;
			NameScope nameScope118 = _scope483;
			NameScope nameScope119 = _scope484;
			NameScope nameScope120 = _scope485;
			NameScope nameScope121 = _scope486;
			NameScope nameScope122 = _scope487;
			NameScope nameScope123 = _scope488;
			NameScope nameScope124 = _scope489;
			NameScope nameScope125 = _scope490;
			NameScope nameScope126 = _scope491;
			NameScope nameScope127 = _scope492;
			NameScope nameScope128 = _scope493;
			NameScope nameScope129 = _scope494;
			NameScope nameScope130 = _scope495;
			NameScope nameScope131 = _scope496;
			NameScope nameScope132 = _scope497;
			NameScope nameScope133 = _scope498;
			NameScope nameScope134 = _scope499;
			NameScope nameScope135 = _scope500;
			NameScope nameScope136 = _scope501;
			NameScope nameScope137 = _scope502;
			NameScope nameScope138 = _scope503;
			NameScope nameScope139 = _scope504;
			NameScope nameScope140 = _scope505;
			NameScope nameScope141 = _scope506;
			NameScope nameScope142 = _scope507;
			NameScope nameScope143 = _scope508;
			NameScope nameScope144 = _scope509;
			NameScope nameScope145 = _scope510;
			NameScope nameScope146 = _scope511;
			NameScope nameScope147 = _scope512;
			NameScope nameScope148 = _scope513;
			NameScope nameScope149 = _scope514;
			NameScope nameScope150 = _scope515;
			NameScope nameScope151 = _scope516;
			NameScope nameScope152 = _scope517;
			NameScope nameScope153 = _scope518;
			NameScope nameScope154 = _scope519;
			NameScope nameScope155 = _scope520;
			NameScope nameScope156 = _scope521;
			NameScope nameScope157 = _scope522;
			NameScope nameScope158 = _scope523;
			NameScope nameScope159 = _scope524;
			NameScope nameScope160 = _scope525;
			NameScope nameScope161 = _scope526;
			NameScope nameScope162 = _scope527;
			NameScope nameScope163 = _scope528;
			NameScope nameScope164 = _scope529;
			NameScope nameScope165 = _scope530;
			NameScope nameScope166 = _scope531;
			NameScope nameScope167 = _scope532;
			NameScope nameScope168 = _scope533;
			NameScope nameScope169 = _scope534;
			NameScope nameScope170 = _scope535;
			NameScope nameScope171 = _scope536;
			NameScope nameScope172 = _scope537;
			NameScope nameScope173 = _scope538;
			NameScope nameScope174 = _scope539;
			NameScope nameScope175 = _scope540;
			NameScope nameScope176 = _scope541;
			NameScope nameScope177 = _scope542;
			NameScope nameScope178 = _scope543;
			NameScope nameScope179 = _scope544;
			NameScope nameScope180 = _scope545;
			NameScope nameScope181 = _scope546;
			NameScope nameScope182 = _scope547;
			NameScope nameScope183 = _scope548;
			NameScope nameScope184 = _scope549;
			NameScope nameScope185 = _scope550;
			NameScope nameScope186 = _scope551;
			NameScope nameScope187 = _scope552;
			NameScope nameScope188 = _scope553;
			NameScope nameScope189 = _scope554;
			NameScope nameScope190 = _scope555;
			NameScope nameScope191 = _scope556;
			NameScope nameScope192 = _scope557;
			NameScope nameScope193 = _scope558;
			NameScope nameScope194 = _scope559;
			NameScope nameScope195 = _scope560;
			NameScope nameScope196 = _scope561;
			NameScope nameScope197 = _scope562;
			NameScope nameScope198 = _scope563;
			NameScope nameScope199 = _scope564;
			NameScope nameScope200 = _scope565;
			NameScope nameScope201 = _scope566;
			NameScope nameScope202 = _scope567;
			NameScope nameScope203 = _scope568;
			NameScope nameScope204 = _scope569;
			NameScope nameScope205 = _scope570;
			NameScope nameScope206 = _scope571;
			NameScope nameScope207 = _scope572;
			NameScope nameScope208 = _scope573;
			NameScope nameScope209 = _scope574;
			NameScope nameScope210 = _scope575;
			NameScope nameScope211 = _scope576;
			NameScope nameScope212 = _scope577;
			NameScope nameScope213 = _scope578;
			NameScope nameScope214 = _scope579;
			NameScope nameScope215 = _scope580;
			NameScope nameScope216 = _scope581;
			NameScope nameScope217 = _scope582;
			NameScope nameScope218 = _scope583;
			NameScope nameScope219 = _scope584;
			NameScope nameScope220 = _scope585;
			NameScope nameScope221 = _scope586;
			NameScope nameScope222 = _scope587;
			NameScope nameScope223 = _scope588;
			NameScope nameScope224 = _scope589;
			NameScope nameScope225 = _scope590;
			NameScope nameScope226 = _scope591;
			NameScope nameScope227 = _scope592;
			NameScope nameScope228 = _scope593;
			NameScope nameScope229 = _scope594;
			NameScope nameScope230 = _scope595;
			NameScope nameScope231 = _scope596;
			NameScope nameScope232 = _scope597;
			NameScope nameScope233 = _scope598;
			NameScope nameScope234 = _scope599;
			NameScope nameScope235 = _scope600;
			NameScope nameScope236 = _scope601;
			NameScope nameScope237 = _scope602;
			NameScope nameScope238 = _scope603;
			NameScope nameScope239 = _scope604;
			NameScope nameScope240 = _scope605;
			NameScope nameScope241 = _scope606;
			NameScope nameScope242 = _scope607;
			NameScope nameScope243 = _scope608;
			NameScope nameScope244 = _scope609;
			NameScope nameScope245 = _scope610;
			NameScope nameScope246 = _scope611;
			NameScope nameScope247 = _scope612;
			NameScope nameScope248 = _scope613;
			NameScope nameScope249 = _scope614;
			NameScope nameScope250 = _scope615;
			NameScope nameScope251 = _scope616;
			NameScope nameScope252 = _scope617;
			NameScope nameScope253 = _scope618;
			NameScope nameScope254 = _scope619;
			NameScope nameScope255 = _scope620;
			NameScope nameScope256 = _scope621;
			NameScope nameScope257 = _scope622;
			NameScope nameScope258 = _scope623;
			NameScope nameScope259 = _scope624;
			NameScope nameScope260 = _scope625;
			NameScope nameScope261 = _scope626;
			NameScope nameScope262 = _scope627;
			NameScope nameScope263 = _scope628;
			NameScope nameScope264 = _scope629;
			NameScope nameScope265 = _scope630;
			NameScope nameScope266 = _scope631;
			NameScope nameScope267 = _scope632;
			NameScope nameScope268 = _scope633;
			NameScope nameScope269 = _scope634;
			NameScope nameScope270 = _scope635;
			NameScope nameScope271 = _scope636;
			NameScope nameScope272 = _scope637;
			NameScope nameScope273 = _scope638;
			NameScope nameScope274 = _scope639;
			NameScope nameScope275 = _scope640;
			NameScope nameScope276 = _scope641;
			NameScope nameScope277 = _scope642;
			NameScope nameScope278 = _scope643;
			NameScope nameScope279 = _scope644;
			NameScope nameScope280 = _scope645;
			NameScope nameScope281 = _scope646;
			NameScope nameScope282 = _scope647;
			NameScope nameScope283 = _scope648;
			NameScope nameScope284 = _scope649;
			NameScope nameScope285 = _scope650;
			NameScope nameScope286 = _scope651;
			NameScope nameScope287 = _scope652;
			NameScope nameScope288 = _scope653;
			NameScope nameScope289 = _scope654;
			NameScope nameScope290 = _scope655;
			NameScope nameScope291 = _scope656;
			NameScope nameScope292 = _scope657;
			NameScope nameScope293 = _scope658;
			NameScope nameScope294 = _scope659;
			NameScope nameScope295 = _scope660;
			NameScope nameScope296 = _scope661;
			NameScope nameScope297 = _scope662;
			NameScope nameScope298 = _scope663;
			NameScope nameScope299 = _scope664;
			NameScope nameScope300 = _scope665;
			NameScope nameScope301 = _scope666;
			NameScope nameScope302 = _scope667;
			NameScope nameScope303 = _scope668;
			NameScope nameScope304 = _scope669;
			NameScope nameScope305 = _scope670;
			NameScope nameScope306 = _scope671;
			NameScope nameScope307 = _scope672;
			NameScope nameScope308 = _scope673;
			NameScope nameScope309 = _scope674;
			NameScope nameScope310 = _scope675;
			NameScope nameScope311 = _scope676;
			NameScope nameScope312 = _scope677;
			NameScope nameScope313 = _scope678;
			NameScope nameScope314 = _scope679;
			NameScope nameScope315 = _scope680;
			NameScope nameScope316 = _scope681;
			NameScope nameScope317 = _scope682;
			NameScope nameScope318 = _scope683;
			NameScope nameScope319 = _scope684;
			NameScope nameScope320 = _scope685;
			NameScope nameScope321 = _scope686;
			NameScope nameScope322 = _scope687;
			NameScope nameScope323 = _scope688;
			NameScope nameScope324 = _scope689;
			NameScope nameScope325 = _scope690;
			NameScope nameScope326 = _scope691;
			NameScope nameScope327 = _scope692;
			NameScope nameScope328 = _scope693;
			NameScope nameScope329 = _scope694;
			NameScope nameScope330 = _scope695;
			NameScope nameScope331 = _scope696;
			NameScope nameScope332 = _scope697;
			NameScope nameScope333 = _scope698;
			NameScope nameScope334 = _scope699;
			NameScope nameScope335 = _scope700;
			NameScope nameScope336 = _scope701;
			NameScope nameScope337 = _scope702;
			NameScope nameScope338 = _scope703;
			NameScope nameScope339 = _scope704;
			NameScope nameScope340 = _scope705;
			NameScope nameScope341 = _scope706;
			NameScope nameScope342 = _scope707;
			NameScope nameScope343 = _scope708;
			NameScope nameScope344 = _scope709;
			NameScope nameScope345 = _scope710;
			NameScope nameScope346 = _scope711;
			NameScope nameScope347 = _scope712;
			NameScope nameScope348 = _scope713;
			NameScope nameScope349 = _scope714;
			NameScope nameScope350 = _scope715;
			NameScope nameScope351 = _scope716;
			NameScope nameScope352 = _scope717;
			NameScope nameScope353 = _scope718;
			NameScope nameScope354 = _scope719;
			NameScope nameScope355 = _scope720;
			NameScope nameScope356 = _scope721;
			NameScope nameScope357 = _scope722;
			NameScope nameScope358 = _scope723;
			NameScope nameScope359 = _scope724;
			NameScope nameScope360 = _scope725;
			NameScope nameScope361 = _scope726;
			NameScope nameScope362 = _scope727;
			NameScope nameScope363 = _scope728;
			NameScope nameScope364 = _scope729;
			NameScope nameScope365 = _scope730;
			NameScope nameScope366 = _scope731;
			NameScope nameScope367 = _scope732;
			NameScope nameScope368 = _scope733;
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label4 = new Label();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label5 = new Label();
			StaticResourceExtension staticResourceExtension121 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension122 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension29 = new AppThemeBindingExtension();
			Grid grid4 = new Grid();
			Grid grid5 = new Grid();
			NameScope nameScope369 = new NameScope();
			NameScope.SetNameScope(grid5, nameScope369);
			label4.transientNamescope = nameScope369;
			label5.transientNamescope = nameScope369;
			formattedString.transientNamescope = nameScope369;
			span.transientNamescope = nameScope369;
			span2.transientNamescope = nameScope369;
			span3.transientNamescope = nameScope369;
			grid4.transientNamescope = nameScope369;
			grid5.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 5.0));
			grid5.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid5.SetValue(VisualElement.MinimumHeightRequestProperty, 32.0);
			grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid5.SetValue(Grid.RowSpacingProperty, 2.0);
			label4.SetValue(Grid.RowProperty, 0);
			bindingExtension2.Mode = BindingMode.OneTime;
			bindingExtension2.Path = "DataRecord.Name";
			XamlServiceProvider xamlServiceProvider91 = new XamlServiceProvider();
			Type? typeFromHandle63 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider91.Add(typeFromHandle63, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding30 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider91);
			label4.SetBinding(Label.TextProperty, binding30);
			grid5.Children.Add(label4);
			label5.SetValue(Grid.RowProperty, 1);
			label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "TextValue";
			XamlServiceProvider xamlServiceProvider92 = new XamlServiceProvider();
			Type? typeFromHandle64 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider92.Add(typeFromHandle64, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider92);
			span.SetBinding(Span.TextProperty, binding31);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = "AdaptedUnitsTitle";
			XamlServiceProvider xamlServiceProvider93 = new XamlServiceProvider();
			Type? typeFromHandle65 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider93.Add(typeFromHandle65, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_23).Assembly));
			BindingBase binding32 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider93);
			span3.SetBinding(Span.TextProperty, binding32);
			formattedString.Spans.Add(span3);
			label5.SetValue(Label.FormattedTextProperty, formattedString);
			grid5.Children.Add(label5);
			grid4.SetValue(Grid.RowProperty, 2);
			staticResourceExtension121.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension123 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider94 = new XamlServiceProvider();
			Type? typeFromHandle66 = typeof(IProvideValueTarget);
			int length;
			object[] array65 = new object[(length = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array65, 3, length);
			array65[0] = appThemeBindingExtension29;
			array65[1] = grid4;
			array65[2] = grid5;
			object obj67;
			xamlServiceProvider94.Add(typeFromHandle66, obj67 = new SimpleValueTargetProvider(array65, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope369, nameScope369, nameScope369, nameScope369, nameScope12, nameScope7, nameScope2 }, root2));
			xamlServiceProvider94.Add(typeof(IReferenceProvider), obj67);
			xamlServiceProvider94.Add(typeof(IRootObjectProvider), obj67);
			xamlServiceProvider94.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			object dark29 = staticResourceExtension123.ProvideValue(xamlServiceProvider94);
			appThemeBindingExtension29.Dark = dark29;
			staticResourceExtension122.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension124 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider95 = new XamlServiceProvider();
			Type? typeFromHandle67 = typeof(IProvideValueTarget);
			int length2;
			object[] array66 = new object[(length2 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array66, 3, length2);
			array66[0] = appThemeBindingExtension29;
			array66[1] = grid4;
			array66[2] = grid5;
			object obj68;
			xamlServiceProvider95.Add(typeFromHandle67, obj68 = new SimpleValueTargetProvider(array66, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope369, nameScope369, nameScope369, nameScope369, nameScope12, nameScope7, nameScope2 }, root2));
			xamlServiceProvider95.Add(typeof(IReferenceProvider), obj68);
			xamlServiceProvider95.Add(typeof(IRootObjectProvider), obj68);
			xamlServiceProvider95.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			object light29 = staticResourceExtension124.ProvideValue(xamlServiceProvider95);
			appThemeBindingExtension29.Light = light29;
			XamlServiceProvider xamlServiceProvider96 = new XamlServiceProvider();
			xamlServiceProvider96.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundColorProperty));
			xamlServiceProvider96.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 21)));
			BindingBase binding33 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension29).ProvideValue((IServiceProvider)xamlServiceProvider96);
			grid4.SetBinding(VisualElement.BackgroundColorProperty, binding33);
			grid4.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid5.Children.Add(grid4);
			return grid5;
		};
		dataRecorderMapWithChartPage.Resources.Add("mobileTemplate", dataTemplate2);
		NameScope _scope734 = nameScope;
		NameScope _scope735 = nameScope;
		NameScope _scope736 = nameScope;
		NameScope _scope737 = nameScope;
		NameScope _scope738 = nameScope;
		NameScope _scope739 = nameScope;
		NameScope _scope740 = nameScope;
		NameScope _scope741 = nameScope;
		NameScope _scope742 = nameScope;
		NameScope _scope743 = nameScope;
		NameScope _scope744 = nameScope;
		NameScope _scope745 = nameScope;
		NameScope _scope746 = nameScope;
		NameScope _scope747 = nameScope;
		NameScope _scope748 = nameScope;
		NameScope _scope749 = nameScope;
		NameScope _scope750 = nameScope;
		NameScope _scope751 = nameScope;
		NameScope _scope752 = nameScope;
		NameScope _scope753 = nameScope;
		NameScope _scope754 = nameScope;
		NameScope _scope755 = nameScope;
		NameScope _scope756 = nameScope;
		NameScope _scope757 = nameScope;
		NameScope _scope758 = nameScope;
		NameScope _scope759 = nameScope;
		NameScope _scope760 = nameScope;
		NameScope _scope761 = nameScope;
		NameScope _scope762 = nameScope;
		NameScope _scope763 = nameScope;
		NameScope _scope764 = nameScope;
		NameScope _scope765 = nameScope;
		NameScope _scope766 = nameScope;
		NameScope _scope767 = nameScope;
		NameScope _scope768 = nameScope;
		NameScope _scope769 = nameScope;
		NameScope _scope770 = nameScope;
		NameScope _scope771 = nameScope;
		NameScope _scope772 = nameScope;
		NameScope _scope773 = nameScope;
		NameScope _scope774 = nameScope;
		NameScope _scope775 = nameScope;
		NameScope _scope776 = nameScope;
		NameScope _scope777 = nameScope;
		NameScope _scope778 = nameScope;
		NameScope _scope779 = nameScope;
		NameScope _scope780 = nameScope;
		NameScope _scope781 = nameScope;
		NameScope _scope782 = nameScope;
		NameScope _scope783 = nameScope;
		NameScope _scope784 = nameScope;
		NameScope _scope785 = nameScope;
		NameScope _scope786 = nameScope;
		NameScope _scope787 = nameScope;
		NameScope _scope788 = nameScope;
		NameScope _scope789 = nameScope;
		NameScope _scope790 = nameScope;
		NameScope _scope791 = nameScope;
		NameScope _scope792 = nameScope;
		NameScope _scope793 = nameScope;
		NameScope _scope794 = nameScope;
		NameScope _scope795 = nameScope;
		NameScope _scope796 = nameScope;
		NameScope _scope797 = nameScope;
		NameScope _scope798 = nameScope;
		NameScope _scope799 = nameScope;
		NameScope _scope800 = nameScope;
		NameScope _scope801 = nameScope;
		NameScope _scope802 = nameScope;
		NameScope _scope803 = nameScope;
		NameScope _scope804 = nameScope;
		NameScope _scope805 = nameScope;
		NameScope _scope806 = nameScope;
		NameScope _scope807 = nameScope;
		NameScope _scope808 = nameScope;
		NameScope _scope809 = nameScope;
		NameScope _scope810 = nameScope;
		NameScope _scope811 = nameScope;
		NameScope _scope812 = nameScope;
		NameScope _scope813 = nameScope;
		NameScope _scope814 = nameScope;
		NameScope _scope815 = nameScope;
		NameScope _scope816 = nameScope;
		NameScope _scope817 = nameScope;
		NameScope _scope818 = nameScope;
		NameScope _scope819 = nameScope;
		NameScope _scope820 = nameScope;
		NameScope _scope821 = nameScope;
		NameScope _scope822 = nameScope;
		NameScope _scope823 = nameScope;
		NameScope _scope824 = nameScope;
		NameScope _scope825 = nameScope;
		NameScope _scope826 = nameScope;
		NameScope _scope827 = nameScope;
		NameScope _scope828 = nameScope;
		NameScope _scope829 = nameScope;
		NameScope _scope830 = nameScope;
		NameScope _scope831 = nameScope;
		NameScope _scope832 = nameScope;
		NameScope _scope833 = nameScope;
		NameScope _scope834 = nameScope;
		NameScope _scope835 = nameScope;
		NameScope _scope836 = nameScope;
		NameScope _scope837 = nameScope;
		NameScope _scope838 = nameScope;
		NameScope _scope839 = nameScope;
		NameScope _scope840 = nameScope;
		NameScope _scope841 = nameScope;
		NameScope _scope842 = nameScope;
		NameScope _scope843 = nameScope;
		NameScope _scope844 = nameScope;
		NameScope _scope845 = nameScope;
		NameScope _scope846 = nameScope;
		NameScope _scope847 = nameScope;
		NameScope _scope848 = nameScope;
		NameScope _scope849 = nameScope;
		NameScope _scope850 = nameScope;
		NameScope _scope851 = nameScope;
		NameScope _scope852 = nameScope;
		NameScope _scope853 = nameScope;
		NameScope _scope854 = nameScope;
		NameScope _scope855 = nameScope;
		NameScope _scope856 = nameScope;
		NameScope _scope857 = nameScope;
		NameScope _scope858 = nameScope;
		NameScope _scope859 = nameScope;
		NameScope _scope860 = nameScope;
		NameScope _scope861 = nameScope;
		NameScope _scope862 = nameScope;
		NameScope _scope863 = nameScope;
		NameScope _scope864 = nameScope;
		NameScope _scope865 = nameScope;
		NameScope _scope866 = nameScope;
		NameScope _scope867 = nameScope;
		NameScope _scope868 = nameScope;
		NameScope _scope869 = nameScope;
		NameScope _scope870 = nameScope;
		NameScope _scope871 = nameScope;
		NameScope _scope872 = nameScope;
		NameScope _scope873 = nameScope;
		NameScope _scope874 = nameScope;
		NameScope _scope875 = nameScope;
		NameScope _scope876 = nameScope;
		NameScope _scope877 = nameScope;
		NameScope _scope878 = nameScope;
		NameScope _scope879 = nameScope;
		NameScope _scope880 = nameScope;
		NameScope _scope881 = nameScope;
		NameScope _scope882 = nameScope;
		NameScope _scope883 = nameScope;
		NameScope _scope884 = nameScope;
		NameScope _scope885 = nameScope;
		NameScope _scope886 = nameScope;
		NameScope _scope887 = nameScope;
		NameScope _scope888 = nameScope;
		NameScope _scope889 = nameScope;
		NameScope _scope890 = nameScope;
		NameScope _scope891 = nameScope;
		NameScope _scope892 = nameScope;
		NameScope _scope893 = nameScope;
		NameScope _scope894 = nameScope;
		NameScope _scope895 = nameScope;
		NameScope _scope896 = nameScope;
		NameScope _scope897 = nameScope;
		NameScope _scope898 = nameScope;
		NameScope _scope899 = nameScope;
		NameScope _scope900 = nameScope;
		NameScope _scope901 = nameScope;
		NameScope _scope902 = nameScope;
		NameScope _scope903 = nameScope;
		NameScope _scope904 = nameScope;
		NameScope _scope905 = nameScope;
		NameScope _scope906 = nameScope;
		NameScope _scope907 = nameScope;
		NameScope _scope908 = nameScope;
		NameScope _scope909 = nameScope;
		NameScope _scope910 = nameScope;
		NameScope _scope911 = nameScope;
		NameScope _scope912 = nameScope;
		NameScope _scope913 = nameScope;
		NameScope _scope914 = nameScope;
		NameScope _scope915 = nameScope;
		NameScope _scope916 = nameScope;
		NameScope _scope917 = nameScope;
		NameScope _scope918 = nameScope;
		NameScope _scope919 = nameScope;
		NameScope _scope920 = nameScope;
		NameScope _scope921 = nameScope;
		NameScope _scope922 = nameScope;
		NameScope _scope923 = nameScope;
		NameScope _scope924 = nameScope;
		NameScope _scope925 = nameScope;
		NameScope _scope926 = nameScope;
		NameScope _scope927 = nameScope;
		NameScope _scope928 = nameScope;
		NameScope _scope929 = nameScope;
		NameScope _scope930 = nameScope;
		NameScope _scope931 = nameScope;
		NameScope _scope932 = nameScope;
		NameScope _scope933 = nameScope;
		NameScope _scope934 = nameScope;
		NameScope _scope935 = nameScope;
		NameScope _scope936 = nameScope;
		NameScope _scope937 = nameScope;
		NameScope _scope938 = nameScope;
		NameScope _scope939 = nameScope;
		NameScope _scope940 = nameScope;
		NameScope _scope941 = nameScope;
		NameScope _scope942 = nameScope;
		NameScope _scope943 = nameScope;
		NameScope _scope944 = nameScope;
		NameScope _scope945 = nameScope;
		NameScope _scope946 = nameScope;
		NameScope _scope947 = nameScope;
		NameScope _scope948 = nameScope;
		NameScope _scope949 = nameScope;
		NameScope _scope950 = nameScope;
		NameScope _scope951 = nameScope;
		NameScope _scope952 = nameScope;
		NameScope _scope953 = nameScope;
		NameScope _scope954 = nameScope;
		NameScope _scope955 = nameScope;
		NameScope _scope956 = nameScope;
		NameScope _scope957 = nameScope;
		NameScope _scope958 = nameScope;
		NameScope _scope959 = nameScope;
		NameScope _scope960 = nameScope;
		NameScope _scope961 = nameScope;
		NameScope _scope962 = nameScope;
		NameScope _scope963 = nameScope;
		NameScope _scope964 = nameScope;
		NameScope _scope965 = nameScope;
		NameScope _scope966 = nameScope;
		NameScope _scope967 = nameScope;
		NameScope _scope968 = nameScope;
		NameScope _scope969 = nameScope;
		NameScope _scope970 = nameScope;
		NameScope _scope971 = nameScope;
		NameScope _scope972 = nameScope;
		NameScope _scope973 = nameScope;
		NameScope _scope974 = nameScope;
		NameScope _scope975 = nameScope;
		NameScope _scope976 = nameScope;
		NameScope _scope977 = nameScope;
		NameScope _scope978 = nameScope;
		NameScope _scope979 = nameScope;
		NameScope _scope980 = nameScope;
		NameScope _scope981 = nameScope;
		NameScope _scope982 = nameScope;
		NameScope _scope983 = nameScope;
		NameScope _scope984 = nameScope;
		NameScope _scope985 = nameScope;
		NameScope _scope986 = nameScope;
		NameScope _scope987 = nameScope;
		NameScope _scope988 = nameScope;
		NameScope _scope989 = nameScope;
		NameScope _scope990 = nameScope;
		NameScope _scope991 = nameScope;
		NameScope _scope992 = nameScope;
		NameScope _scope993 = nameScope;
		NameScope _scope994 = nameScope;
		NameScope _scope995 = nameScope;
		NameScope _scope996 = nameScope;
		NameScope _scope997 = nameScope;
		NameScope _scope998 = nameScope;
		NameScope _scope999 = nameScope;
		NameScope _scope1000 = nameScope;
		NameScope _scope1001 = nameScope;
		NameScope _scope1002 = nameScope;
		NameScope _scope1003 = nameScope;
		NameScope _scope1004 = nameScope;
		NameScope _scope1005 = nameScope;
		NameScope _scope1006 = nameScope;
		NameScope _scope1007 = nameScope;
		NameScope _scope1008 = nameScope;
		NameScope _scope1009 = nameScope;
		NameScope _scope1010 = nameScope;
		NameScope _scope1011 = nameScope;
		NameScope _scope1012 = nameScope;
		NameScope _scope1013 = nameScope;
		NameScope _scope1014 = nameScope;
		NameScope _scope1015 = nameScope;
		NameScope _scope1016 = nameScope;
		NameScope _scope1017 = nameScope;
		NameScope _scope1018 = nameScope;
		NameScope _scope1019 = nameScope;
		NameScope _scope1020 = nameScope;
		NameScope _scope1021 = nameScope;
		NameScope _scope1022 = nameScope;
		NameScope _scope1023 = nameScope;
		NameScope _scope1024 = nameScope;
		NameScope _scope1025 = nameScope;
		NameScope _scope1026 = nameScope;
		NameScope _scope1027 = nameScope;
		NameScope _scope1028 = nameScope;
		NameScope _scope1029 = nameScope;
		NameScope _scope1030 = nameScope;
		NameScope _scope1031 = nameScope;
		NameScope _scope1032 = nameScope;
		NameScope _scope1033 = nameScope;
		NameScope _scope1034 = nameScope;
		NameScope _scope1035 = nameScope;
		NameScope _scope1036 = nameScope;
		NameScope _scope1037 = nameScope;
		NameScope _scope1038 = nameScope;
		NameScope _scope1039 = nameScope;
		NameScope _scope1040 = nameScope;
		NameScope _scope1041 = nameScope;
		NameScope _scope1042 = nameScope;
		NameScope _scope1043 = nameScope;
		NameScope _scope1044 = nameScope;
		NameScope _scope1045 = nameScope;
		NameScope _scope1046 = nameScope;
		NameScope _scope1047 = nameScope;
		NameScope _scope1048 = nameScope;
		NameScope _scope1049 = nameScope;
		NameScope _scope1050 = nameScope;
		NameScope _scope1051 = nameScope;
		NameScope _scope1052 = nameScope;
		NameScope _scope1053 = nameScope;
		NameScope _scope1054 = nameScope;
		NameScope _scope1055 = nameScope;
		NameScope _scope1056 = nameScope;
		NameScope _scope1057 = nameScope;
		NameScope _scope1058 = nameScope;
		NameScope _scope1059 = nameScope;
		NameScope _scope1060 = nameScope;
		NameScope _scope1061 = nameScope;
		NameScope _scope1062 = nameScope;
		NameScope _scope1063 = nameScope;
		NameScope _scope1064 = nameScope;
		NameScope _scope1065 = nameScope;
		NameScope _scope1066 = nameScope;
		NameScope _scope1067 = nameScope;
		NameScope _scope1068 = nameScope;
		NameScope _scope1069 = nameScope;
		NameScope _scope1070 = nameScope;
		NameScope _scope1071 = nameScope;
		NameScope _scope1072 = nameScope;
		NameScope _scope1073 = nameScope;
		NameScope _scope1074 = nameScope;
		NameScope _scope1075 = nameScope;
		NameScope _scope1076 = nameScope;
		NameScope _scope1077 = nameScope;
		NameScope _scope1078 = nameScope;
		NameScope _scope1079 = nameScope;
		NameScope _scope1080 = nameScope;
		NameScope _scope1081 = nameScope;
		NameScope _scope1082 = nameScope;
		NameScope _scope1083 = nameScope;
		NameScope _scope1084 = nameScope;
		NameScope _scope1085 = nameScope;
		NameScope _scope1086 = nameScope;
		NameScope _scope1087 = nameScope;
		NameScope _scope1088 = nameScope;
		NameScope _scope1089 = nameScope;
		NameScope _scope1090 = nameScope;
		NameScope _scope1091 = nameScope;
		NameScope _scope1092 = nameScope;
		NameScope _scope1093 = nameScope;
		NameScope _scope1094 = nameScope;
		NameScope _scope1095 = nameScope;
		NameScope _scope1096 = nameScope;
		NameScope _scope1097 = nameScope;
		NameScope _scope1098 = nameScope;
		NameScope _scope1099 = nameScope;
		NameScope _scope1100 = nameScope;
		object[] array3 = new object[0 + 2];
		array3[0] = dataTemplate3;
		array3[1] = dataRecorderMapWithChartPage;
		object[] parentValues3 = array3;
		DataRecorderMapWithChartPage root3 = dataRecorderMapWithChartPage;
		dataTemplate3.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope734;
			NameScope nameScope3 = _scope735;
			NameScope nameScope4 = _scope736;
			NameScope nameScope5 = _scope737;
			NameScope nameScope6 = _scope738;
			NameScope nameScope7 = _scope739;
			NameScope nameScope8 = _scope740;
			NameScope nameScope9 = _scope741;
			NameScope nameScope10 = _scope742;
			NameScope nameScope11 = _scope743;
			NameScope nameScope12 = _scope744;
			NameScope nameScope13 = _scope745;
			NameScope nameScope14 = _scope746;
			NameScope nameScope15 = _scope747;
			NameScope nameScope16 = _scope748;
			NameScope nameScope17 = _scope749;
			NameScope nameScope18 = _scope750;
			NameScope nameScope19 = _scope751;
			NameScope nameScope20 = _scope752;
			NameScope nameScope21 = _scope753;
			NameScope nameScope22 = _scope754;
			NameScope nameScope23 = _scope755;
			NameScope nameScope24 = _scope756;
			NameScope nameScope25 = _scope757;
			NameScope nameScope26 = _scope758;
			NameScope nameScope27 = _scope759;
			NameScope nameScope28 = _scope760;
			NameScope nameScope29 = _scope761;
			NameScope nameScope30 = _scope762;
			NameScope nameScope31 = _scope763;
			NameScope nameScope32 = _scope764;
			NameScope nameScope33 = _scope765;
			NameScope nameScope34 = _scope766;
			NameScope nameScope35 = _scope767;
			NameScope nameScope36 = _scope768;
			NameScope nameScope37 = _scope769;
			NameScope nameScope38 = _scope770;
			NameScope nameScope39 = _scope771;
			NameScope nameScope40 = _scope772;
			NameScope nameScope41 = _scope773;
			NameScope nameScope42 = _scope774;
			NameScope nameScope43 = _scope775;
			NameScope nameScope44 = _scope776;
			NameScope nameScope45 = _scope777;
			NameScope nameScope46 = _scope778;
			NameScope nameScope47 = _scope779;
			NameScope nameScope48 = _scope780;
			NameScope nameScope49 = _scope781;
			NameScope nameScope50 = _scope782;
			NameScope nameScope51 = _scope783;
			NameScope nameScope52 = _scope784;
			NameScope nameScope53 = _scope785;
			NameScope nameScope54 = _scope786;
			NameScope nameScope55 = _scope787;
			NameScope nameScope56 = _scope788;
			NameScope nameScope57 = _scope789;
			NameScope nameScope58 = _scope790;
			NameScope nameScope59 = _scope791;
			NameScope nameScope60 = _scope792;
			NameScope nameScope61 = _scope793;
			NameScope nameScope62 = _scope794;
			NameScope nameScope63 = _scope795;
			NameScope nameScope64 = _scope796;
			NameScope nameScope65 = _scope797;
			NameScope nameScope66 = _scope798;
			NameScope nameScope67 = _scope799;
			NameScope nameScope68 = _scope800;
			NameScope nameScope69 = _scope801;
			NameScope nameScope70 = _scope802;
			NameScope nameScope71 = _scope803;
			NameScope nameScope72 = _scope804;
			NameScope nameScope73 = _scope805;
			NameScope nameScope74 = _scope806;
			NameScope nameScope75 = _scope807;
			NameScope nameScope76 = _scope808;
			NameScope nameScope77 = _scope809;
			NameScope nameScope78 = _scope810;
			NameScope nameScope79 = _scope811;
			NameScope nameScope80 = _scope812;
			NameScope nameScope81 = _scope813;
			NameScope nameScope82 = _scope814;
			NameScope nameScope83 = _scope815;
			NameScope nameScope84 = _scope816;
			NameScope nameScope85 = _scope817;
			NameScope nameScope86 = _scope818;
			NameScope nameScope87 = _scope819;
			NameScope nameScope88 = _scope820;
			NameScope nameScope89 = _scope821;
			NameScope nameScope90 = _scope822;
			NameScope nameScope91 = _scope823;
			NameScope nameScope92 = _scope824;
			NameScope nameScope93 = _scope825;
			NameScope nameScope94 = _scope826;
			NameScope nameScope95 = _scope827;
			NameScope nameScope96 = _scope828;
			NameScope nameScope97 = _scope829;
			NameScope nameScope98 = _scope830;
			NameScope nameScope99 = _scope831;
			NameScope nameScope100 = _scope832;
			NameScope nameScope101 = _scope833;
			NameScope nameScope102 = _scope834;
			NameScope nameScope103 = _scope835;
			NameScope nameScope104 = _scope836;
			NameScope nameScope105 = _scope837;
			NameScope nameScope106 = _scope838;
			NameScope nameScope107 = _scope839;
			NameScope nameScope108 = _scope840;
			NameScope nameScope109 = _scope841;
			NameScope nameScope110 = _scope842;
			NameScope nameScope111 = _scope843;
			NameScope nameScope112 = _scope844;
			NameScope nameScope113 = _scope845;
			NameScope nameScope114 = _scope846;
			NameScope nameScope115 = _scope847;
			NameScope nameScope116 = _scope848;
			NameScope nameScope117 = _scope849;
			NameScope nameScope118 = _scope850;
			NameScope nameScope119 = _scope851;
			NameScope nameScope120 = _scope852;
			NameScope nameScope121 = _scope853;
			NameScope nameScope122 = _scope854;
			NameScope nameScope123 = _scope855;
			NameScope nameScope124 = _scope856;
			NameScope nameScope125 = _scope857;
			NameScope nameScope126 = _scope858;
			NameScope nameScope127 = _scope859;
			NameScope nameScope128 = _scope860;
			NameScope nameScope129 = _scope861;
			NameScope nameScope130 = _scope862;
			NameScope nameScope131 = _scope863;
			NameScope nameScope132 = _scope864;
			NameScope nameScope133 = _scope865;
			NameScope nameScope134 = _scope866;
			NameScope nameScope135 = _scope867;
			NameScope nameScope136 = _scope868;
			NameScope nameScope137 = _scope869;
			NameScope nameScope138 = _scope870;
			NameScope nameScope139 = _scope871;
			NameScope nameScope140 = _scope872;
			NameScope nameScope141 = _scope873;
			NameScope nameScope142 = _scope874;
			NameScope nameScope143 = _scope875;
			NameScope nameScope144 = _scope876;
			NameScope nameScope145 = _scope877;
			NameScope nameScope146 = _scope878;
			NameScope nameScope147 = _scope879;
			NameScope nameScope148 = _scope880;
			NameScope nameScope149 = _scope881;
			NameScope nameScope150 = _scope882;
			NameScope nameScope151 = _scope883;
			NameScope nameScope152 = _scope884;
			NameScope nameScope153 = _scope885;
			NameScope nameScope154 = _scope886;
			NameScope nameScope155 = _scope887;
			NameScope nameScope156 = _scope888;
			NameScope nameScope157 = _scope889;
			NameScope nameScope158 = _scope890;
			NameScope nameScope159 = _scope891;
			NameScope nameScope160 = _scope892;
			NameScope nameScope161 = _scope893;
			NameScope nameScope162 = _scope894;
			NameScope nameScope163 = _scope895;
			NameScope nameScope164 = _scope896;
			NameScope nameScope165 = _scope897;
			NameScope nameScope166 = _scope898;
			NameScope nameScope167 = _scope899;
			NameScope nameScope168 = _scope900;
			NameScope nameScope169 = _scope901;
			NameScope nameScope170 = _scope902;
			NameScope nameScope171 = _scope903;
			NameScope nameScope172 = _scope904;
			NameScope nameScope173 = _scope905;
			NameScope nameScope174 = _scope906;
			NameScope nameScope175 = _scope907;
			NameScope nameScope176 = _scope908;
			NameScope nameScope177 = _scope909;
			NameScope nameScope178 = _scope910;
			NameScope nameScope179 = _scope911;
			NameScope nameScope180 = _scope912;
			NameScope nameScope181 = _scope913;
			NameScope nameScope182 = _scope914;
			NameScope nameScope183 = _scope915;
			NameScope nameScope184 = _scope916;
			NameScope nameScope185 = _scope917;
			NameScope nameScope186 = _scope918;
			NameScope nameScope187 = _scope919;
			NameScope nameScope188 = _scope920;
			NameScope nameScope189 = _scope921;
			NameScope nameScope190 = _scope922;
			NameScope nameScope191 = _scope923;
			NameScope nameScope192 = _scope924;
			NameScope nameScope193 = _scope925;
			NameScope nameScope194 = _scope926;
			NameScope nameScope195 = _scope927;
			NameScope nameScope196 = _scope928;
			NameScope nameScope197 = _scope929;
			NameScope nameScope198 = _scope930;
			NameScope nameScope199 = _scope931;
			NameScope nameScope200 = _scope932;
			NameScope nameScope201 = _scope933;
			NameScope nameScope202 = _scope934;
			NameScope nameScope203 = _scope935;
			NameScope nameScope204 = _scope936;
			NameScope nameScope205 = _scope937;
			NameScope nameScope206 = _scope938;
			NameScope nameScope207 = _scope939;
			NameScope nameScope208 = _scope940;
			NameScope nameScope209 = _scope941;
			NameScope nameScope210 = _scope942;
			NameScope nameScope211 = _scope943;
			NameScope nameScope212 = _scope944;
			NameScope nameScope213 = _scope945;
			NameScope nameScope214 = _scope946;
			NameScope nameScope215 = _scope947;
			NameScope nameScope216 = _scope948;
			NameScope nameScope217 = _scope949;
			NameScope nameScope218 = _scope950;
			NameScope nameScope219 = _scope951;
			NameScope nameScope220 = _scope952;
			NameScope nameScope221 = _scope953;
			NameScope nameScope222 = _scope954;
			NameScope nameScope223 = _scope955;
			NameScope nameScope224 = _scope956;
			NameScope nameScope225 = _scope957;
			NameScope nameScope226 = _scope958;
			NameScope nameScope227 = _scope959;
			NameScope nameScope228 = _scope960;
			NameScope nameScope229 = _scope961;
			NameScope nameScope230 = _scope962;
			NameScope nameScope231 = _scope963;
			NameScope nameScope232 = _scope964;
			NameScope nameScope233 = _scope965;
			NameScope nameScope234 = _scope966;
			NameScope nameScope235 = _scope967;
			NameScope nameScope236 = _scope968;
			NameScope nameScope237 = _scope969;
			NameScope nameScope238 = _scope970;
			NameScope nameScope239 = _scope971;
			NameScope nameScope240 = _scope972;
			NameScope nameScope241 = _scope973;
			NameScope nameScope242 = _scope974;
			NameScope nameScope243 = _scope975;
			NameScope nameScope244 = _scope976;
			NameScope nameScope245 = _scope977;
			NameScope nameScope246 = _scope978;
			NameScope nameScope247 = _scope979;
			NameScope nameScope248 = _scope980;
			NameScope nameScope249 = _scope981;
			NameScope nameScope250 = _scope982;
			NameScope nameScope251 = _scope983;
			NameScope nameScope252 = _scope984;
			NameScope nameScope253 = _scope985;
			NameScope nameScope254 = _scope986;
			NameScope nameScope255 = _scope987;
			NameScope nameScope256 = _scope988;
			NameScope nameScope257 = _scope989;
			NameScope nameScope258 = _scope990;
			NameScope nameScope259 = _scope991;
			NameScope nameScope260 = _scope992;
			NameScope nameScope261 = _scope993;
			NameScope nameScope262 = _scope994;
			NameScope nameScope263 = _scope995;
			NameScope nameScope264 = _scope996;
			NameScope nameScope265 = _scope997;
			NameScope nameScope266 = _scope998;
			NameScope nameScope267 = _scope999;
			NameScope nameScope268 = _scope1000;
			NameScope nameScope269 = _scope1001;
			NameScope nameScope270 = _scope1002;
			NameScope nameScope271 = _scope1003;
			NameScope nameScope272 = _scope1004;
			NameScope nameScope273 = _scope1005;
			NameScope nameScope274 = _scope1006;
			NameScope nameScope275 = _scope1007;
			NameScope nameScope276 = _scope1008;
			NameScope nameScope277 = _scope1009;
			NameScope nameScope278 = _scope1010;
			NameScope nameScope279 = _scope1011;
			NameScope nameScope280 = _scope1012;
			NameScope nameScope281 = _scope1013;
			NameScope nameScope282 = _scope1014;
			NameScope nameScope283 = _scope1015;
			NameScope nameScope284 = _scope1016;
			NameScope nameScope285 = _scope1017;
			NameScope nameScope286 = _scope1018;
			NameScope nameScope287 = _scope1019;
			NameScope nameScope288 = _scope1020;
			NameScope nameScope289 = _scope1021;
			NameScope nameScope290 = _scope1022;
			NameScope nameScope291 = _scope1023;
			NameScope nameScope292 = _scope1024;
			NameScope nameScope293 = _scope1025;
			NameScope nameScope294 = _scope1026;
			NameScope nameScope295 = _scope1027;
			NameScope nameScope296 = _scope1028;
			NameScope nameScope297 = _scope1029;
			NameScope nameScope298 = _scope1030;
			NameScope nameScope299 = _scope1031;
			NameScope nameScope300 = _scope1032;
			NameScope nameScope301 = _scope1033;
			NameScope nameScope302 = _scope1034;
			NameScope nameScope303 = _scope1035;
			NameScope nameScope304 = _scope1036;
			NameScope nameScope305 = _scope1037;
			NameScope nameScope306 = _scope1038;
			NameScope nameScope307 = _scope1039;
			NameScope nameScope308 = _scope1040;
			NameScope nameScope309 = _scope1041;
			NameScope nameScope310 = _scope1042;
			NameScope nameScope311 = _scope1043;
			NameScope nameScope312 = _scope1044;
			NameScope nameScope313 = _scope1045;
			NameScope nameScope314 = _scope1046;
			NameScope nameScope315 = _scope1047;
			NameScope nameScope316 = _scope1048;
			NameScope nameScope317 = _scope1049;
			NameScope nameScope318 = _scope1050;
			NameScope nameScope319 = _scope1051;
			NameScope nameScope320 = _scope1052;
			NameScope nameScope321 = _scope1053;
			NameScope nameScope322 = _scope1054;
			NameScope nameScope323 = _scope1055;
			NameScope nameScope324 = _scope1056;
			NameScope nameScope325 = _scope1057;
			NameScope nameScope326 = _scope1058;
			NameScope nameScope327 = _scope1059;
			NameScope nameScope328 = _scope1060;
			NameScope nameScope329 = _scope1061;
			NameScope nameScope330 = _scope1062;
			NameScope nameScope331 = _scope1063;
			NameScope nameScope332 = _scope1064;
			NameScope nameScope333 = _scope1065;
			NameScope nameScope334 = _scope1066;
			NameScope nameScope335 = _scope1067;
			NameScope nameScope336 = _scope1068;
			NameScope nameScope337 = _scope1069;
			NameScope nameScope338 = _scope1070;
			NameScope nameScope339 = _scope1071;
			NameScope nameScope340 = _scope1072;
			NameScope nameScope341 = _scope1073;
			NameScope nameScope342 = _scope1074;
			NameScope nameScope343 = _scope1075;
			NameScope nameScope344 = _scope1076;
			NameScope nameScope345 = _scope1077;
			NameScope nameScope346 = _scope1078;
			NameScope nameScope347 = _scope1079;
			NameScope nameScope348 = _scope1080;
			NameScope nameScope349 = _scope1081;
			NameScope nameScope350 = _scope1082;
			NameScope nameScope351 = _scope1083;
			NameScope nameScope352 = _scope1084;
			NameScope nameScope353 = _scope1085;
			NameScope nameScope354 = _scope1086;
			NameScope nameScope355 = _scope1087;
			NameScope nameScope356 = _scope1088;
			NameScope nameScope357 = _scope1089;
			NameScope nameScope358 = _scope1090;
			NameScope nameScope359 = _scope1091;
			NameScope nameScope360 = _scope1092;
			NameScope nameScope361 = _scope1093;
			NameScope nameScope362 = _scope1094;
			NameScope nameScope363 = _scope1095;
			NameScope nameScope364 = _scope1096;
			NameScope nameScope365 = _scope1097;
			NameScope nameScope366 = _scope1098;
			NameScope nameScope367 = _scope1099;
			NameScope nameScope368 = _scope1100;
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label4 = new Label();
			BindingExtension bindingExtension3 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label5 = new Label();
			StaticResourceExtension staticResourceExtension121 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension122 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension29 = new AppThemeBindingExtension();
			Grid grid4 = new Grid();
			Grid grid5 = new Grid();
			NameScope nameScope369 = new NameScope();
			NameScope.SetNameScope(grid5, nameScope369);
			label4.transientNamescope = nameScope369;
			label5.transientNamescope = nameScope369;
			formattedString.transientNamescope = nameScope369;
			span.transientNamescope = nameScope369;
			span2.transientNamescope = nameScope369;
			span3.transientNamescope = nameScope369;
			grid4.transientNamescope = nameScope369;
			grid5.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 5.0));
			grid5.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid5.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid5.SetValue(VisualElement.MinimumHeightRequestProperty, 32.0);
			grid5.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid5.SetValue(Grid.RowSpacingProperty, 2.0);
			label4.SetValue(Grid.RowProperty, 0);
			label4.SetValue(Grid.ColumnProperty, 0);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "DataRecord.Name";
			XamlServiceProvider xamlServiceProvider91 = new XamlServiceProvider();
			Type? typeFromHandle63 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver2.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider91.Add(typeFromHandle63, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding30 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider91);
			label4.SetBinding(Label.TextProperty, binding30);
			grid5.Children.Add(label4);
			label5.SetValue(Grid.RowProperty, 0);
			label5.SetValue(Grid.ColumnProperty, 1);
			label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			label5.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "TextValue";
			XamlServiceProvider xamlServiceProvider92 = new XamlServiceProvider();
			Type? typeFromHandle64 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver3.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider92.Add(typeFromHandle64, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider92);
			span.SetBinding(Span.TextProperty, binding31);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "AdaptedUnitsTitle";
			XamlServiceProvider xamlServiceProvider93 = new XamlServiceProvider();
			Type? typeFromHandle65 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver4.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
			xmlNamespaceResolver4.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
			xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider93.Add(typeFromHandle65, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_24).Assembly));
			BindingBase binding32 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider93);
			span3.SetBinding(Span.TextProperty, binding32);
			formattedString.Spans.Add(span3);
			label5.SetValue(Label.FormattedTextProperty, formattedString);
			grid5.Children.Add(label5);
			grid4.SetValue(Grid.RowProperty, 1);
			grid4.SetValue(Grid.ColumnProperty, 0);
			grid4.SetValue(Grid.ColumnSpanProperty, 2);
			staticResourceExtension121.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension123 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider94 = new XamlServiceProvider();
			Type? typeFromHandle66 = typeof(IProvideValueTarget);
			int length;
			object[] array65 = new object[(length = parentValues3.Length) + 3];
			Array.Copy(parentValues3, 0, array65, 3, length);
			array65[0] = appThemeBindingExtension29;
			array65[1] = grid4;
			array65[2] = grid5;
			object obj67;
			xamlServiceProvider94.Add(typeFromHandle66, obj67 = new SimpleValueTargetProvider(array65, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope369, nameScope369, nameScope369, nameScope369, nameScope14, nameScope7, nameScope2 }, root3));
			xamlServiceProvider94.Add(typeof(IReferenceProvider), obj67);
			xamlServiceProvider94.Add(typeof(IRootObjectProvider), obj67);
			xamlServiceProvider94.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			object dark29 = staticResourceExtension123.ProvideValue(xamlServiceProvider94);
			appThemeBindingExtension29.Dark = dark29;
			staticResourceExtension122.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension124 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider95 = new XamlServiceProvider();
			Type? typeFromHandle67 = typeof(IProvideValueTarget);
			int length2;
			object[] array66 = new object[(length2 = parentValues3.Length) + 3];
			Array.Copy(parentValues3, 0, array66, 3, length2);
			array66[0] = appThemeBindingExtension29;
			array66[1] = grid4;
			array66[2] = grid5;
			object obj68;
			xamlServiceProvider95.Add(typeFromHandle67, obj68 = new SimpleValueTargetProvider(array66, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope369, nameScope369, nameScope369, nameScope369, nameScope14, nameScope7, nameScope2 }, root3));
			xamlServiceProvider95.Add(typeof(IReferenceProvider), obj68);
			xamlServiceProvider95.Add(typeof(IRootObjectProvider), obj68);
			xamlServiceProvider95.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			object light29 = staticResourceExtension124.ProvideValue(xamlServiceProvider95);
			appThemeBindingExtension29.Light = light29;
			XamlServiceProvider xamlServiceProvider96 = new XamlServiceProvider();
			xamlServiceProvider96.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid4, VisualElement.BackgroundColorProperty));
			xamlServiceProvider96.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
			BindingBase binding33 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension29).ProvideValue((IServiceProvider)xamlServiceProvider96);
			grid4.SetBinding(VisualElement.BackgroundColorProperty, binding33);
			grid4.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid5.Children.Add(grid4);
			return grid5;
		};
		dataRecorderMapWithChartPage.Resources.Add("tabletTemplate", dataTemplate3);
		grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(new GridLength(0.4, GridUnitType.Star)), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(new GridLength(0.6, GridUnitType.Star))));
		map.SetValue(Grid.RowProperty, 0);
		map.SetValue(Microsoft.Maui.Controls.Maps.Map.IsScrollEnabledProperty, true);
		map.SetValue(Microsoft.Maui.Controls.Maps.Map.IsShowingUserProperty, false);
		map.SetValue(Microsoft.Maui.Controls.Maps.Map.IsZoomEnabledProperty, true);
		map.MapClicked += dataRecorderMapWithChartPage.map_MapClicked;
		map.SetValue(Microsoft.Maui.Controls.Maps.Map.MapTypeProperty, MapType.Street);
		grid3.Children.Add(map);
		grid.SetValue(Grid.RowProperty, 1);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto)));
		grid.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		iconTintButton.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = appThemeBindingExtension;
		array4[1] = iconTintButton;
		array4[2] = grid;
		array4[3] = grid3;
		array4[4] = dataRecorderMapWithChartPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 17)));
		object dark = staticResourceExtension61.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension;
		array5[1] = iconTintButton;
		array5[2] = grid;
		array5[3] = grid3;
		array5[4] = dataRecorderMapWithChartPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 17)));
		object light = staticResourceExtension62.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 17)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		iconTintButton.SetBinding(IconTintButton.EnabledTintColorProperty, binding);
		iconTintButton.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_play.png"));
		iconTintButton.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton.Tapped += dataRecorderMapWithChartPage.btnPlay_Clicked;
		iconTintButton.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton);
		iconTintButton2.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension3.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension2;
		array6[1] = iconTintButton2;
		array6[2] = grid;
		array6[3] = grid3;
		array6[4] = dataRecorderMapWithChartPage;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object dark2 = staticResourceExtension63.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension4.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension2;
		array7[1] = iconTintButton2;
		array7[2] = grid;
		array7[3] = grid3;
		array7[4] = dataRecorderMapWithChartPage;
		object obj4;
		xamlServiceProvider5.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object light2 = staticResourceExtension64.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton2, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		iconTintButton2.SetBinding(IconTintButton.EnabledTintColorProperty, binding2);
		iconTintButton2.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton2.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_pause.png"));
		iconTintButton2.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		iconTintButton2.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton2.Tapped += dataRecorderMapWithChartPage.btnPause_Clicked;
		iconTintButton2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton2);
		iconTintButton3.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension5.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension3;
		array8[1] = iconTintButton3;
		array8[2] = grid;
		array8[3] = grid3;
		array8[4] = dataRecorderMapWithChartPage;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 17)));
		object dark3 = staticResourceExtension65.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension6.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension3;
		array9[1] = iconTintButton3;
		array9[2] = grid;
		array9[3] = grid3;
		array9[4] = dataRecorderMapWithChartPage;
		object obj6;
		xamlServiceProvider8.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 17)));
		object light3 = staticResourceExtension66.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton3, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(143, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider9);
		iconTintButton3.SetBinding(IconTintButton.EnabledTintColorProperty, binding3);
		iconTintButton3.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton3.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_rewind.png"));
		iconTintButton3.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton3.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton3.Tapped += dataRecorderMapWithChartPage.btnStepPrev_Clicked;
		iconTintButton3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton3);
		iconTintButton4.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension7.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension4;
		array10[1] = iconTintButton4;
		array10[2] = grid;
		array10[3] = grid3;
		array10[4] = dataRecorderMapWithChartPage;
		object obj7;
		xamlServiceProvider10.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		object dark4 = staticResourceExtension67.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension8.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = appThemeBindingExtension4;
		array11[1] = iconTintButton4;
		array11[2] = grid;
		array11[3] = grid3;
		array11[4] = dataRecorderMapWithChartPage;
		object obj8;
		xamlServiceProvider11.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		object light4 = staticResourceExtension68.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton4, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider12);
		iconTintButton4.SetBinding(IconTintButton.EnabledTintColorProperty, binding4);
		iconTintButton4.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton4.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_forward.png"));
		iconTintButton4.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton4.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton4.Tapped += dataRecorderMapWithChartPage.btnStepNext_Clicked;
		iconTintButton4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton4);
		label.SetValue(Grid.ColumnProperty, 3);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = label;
		array12[1] = grid;
		array12[2] = grid3;
		array12[3] = dataRecorderMapWithChartPage;
		object obj9;
		xamlServiceProvider13.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array12, BindableObject.BindingContextProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj9);
		object obj10 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider13);
		label.SetValue(BindableObject.BindingContextProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "CurrentSpeedTitle";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("maps", "http://schemas.microsoft.com/dotnet/2021/maui/maps");
		xmlNamespaceResolver.Add("sfchart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider14.Add(typeFromHandle10, new XamlTypeResolver(xmlNamespaceResolver, typeof(DataRecorderMapWithChartPage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider14);
		label.SetBinding(Label.TextProperty, binding5);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
		grid.Children.Add(label);
		iconTintButton5.SetValue(Grid.ColumnProperty, 4);
		staticResourceExtension9.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = appThemeBindingExtension5;
		array13[1] = iconTintButton5;
		array13[2] = grid;
		array13[3] = grid3;
		array13[4] = dataRecorderMapWithChartPage;
		object obj11;
		xamlServiceProvider15.Add(typeFromHandle11, obj11 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(173, 17)));
		object dark5 = staticResourceExtension69.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension10.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = appThemeBindingExtension5;
		array14[1] = iconTintButton5;
		array14[2] = grid;
		array14[3] = grid3;
		array14[4] = dataRecorderMapWithChartPage;
		object obj12;
		xamlServiceProvider16.Add(typeFromHandle12, obj12 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(173, 17)));
		object light5 = staticResourceExtension70.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton5, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(173, 17)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider17);
		iconTintButton5.SetBinding(IconTintButton.EnabledTintColorProperty, binding6);
		iconTintButton5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		iconTintButton5.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton5.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_collapse.png"));
		iconTintButton5.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton5.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton5.Tapped += dataRecorderMapWithChartPage.collapseButton_Clicked;
		iconTintButton5.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton5);
		iconTintButton6.SetValue(Grid.ColumnProperty, 5);
		staticResourceExtension11.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = appThemeBindingExtension6;
		array15[1] = iconTintButton6;
		array15[2] = grid;
		array15[3] = grid3;
		array15[4] = dataRecorderMapWithChartPage;
		object obj13;
		xamlServiceProvider18.Add(typeFromHandle13, obj13 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		object dark6 = staticResourceExtension71.ProvideValue(xamlServiceProvider18);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension12.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = appThemeBindingExtension6;
		array16[1] = iconTintButton6;
		array16[2] = grid;
		array16[3] = grid3;
		array16[4] = dataRecorderMapWithChartPage;
		object obj14;
		xamlServiceProvider19.Add(typeFromHandle14, obj14 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		object light6 = staticResourceExtension72.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		xamlServiceProvider20.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton6, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 17)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider20);
		iconTintButton6.SetBinding(IconTintButton.EnabledTintColorProperty, binding7);
		iconTintButton6.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		iconTintButton6.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton6.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_expand.png"));
		iconTintButton6.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton6.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		iconTintButton6.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton6.Tapped += dataRecorderMapWithChartPage.expandButton_Clicked;
		iconTintButton6.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton6);
		iconTintButton7.SetValue(Grid.ColumnProperty, 6);
		staticResourceExtension13.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = appThemeBindingExtension7;
		array17[1] = iconTintButton7;
		array17[2] = grid;
		array17[3] = grid3;
		array17[4] = dataRecorderMapWithChartPage;
		object obj15;
		xamlServiceProvider21.Add(typeFromHandle15, obj15 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(198, 17)));
		object dark7 = staticResourceExtension73.ProvideValue(xamlServiceProvider21);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension14.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = appThemeBindingExtension7;
		array18[1] = iconTintButton7;
		array18[2] = grid;
		array18[3] = grid3;
		array18[4] = dataRecorderMapWithChartPage;
		object obj16;
		xamlServiceProvider22.Add(typeFromHandle16, obj16 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(198, 17)));
		object light7 = staticResourceExtension74.ProvideValue(xamlServiceProvider22);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		xamlServiceProvider23.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton7, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(198, 17)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider23);
		iconTintButton7.SetBinding(IconTintButton.EnabledTintColorProperty, binding8);
		iconTintButton7.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		iconTintButton7.SetValue(IconTintButton.IconHeightProperty, 18.0);
		iconTintButton7.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("toolbar_zoomin.png"));
		iconTintButton7.SetValue(IconTintButton.IconWidthProperty, 18.0);
		iconTintButton7.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton7.Tapped += dataRecorderMapWithChartPage.zoomModeButton_Clicked;
		iconTintButton7.SetValue(IconTintButton.TextProperty, "X");
		staticResourceExtension15.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 5];
		array19[0] = appThemeBindingExtension8;
		array19[1] = iconTintButton7;
		array19[2] = grid;
		array19[3] = grid3;
		array19[4] = dataRecorderMapWithChartPage;
		object obj17;
		xamlServiceProvider24.Add(typeFromHandle17, obj17 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 17)));
		object dark8 = staticResourceExtension75.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension16.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 5];
		array20[0] = appThemeBindingExtension8;
		array20[1] = iconTintButton7;
		array20[2] = grid;
		array20[3] = grid3;
		array20[4] = dataRecorderMapWithChartPage;
		object obj18;
		xamlServiceProvider25.Add(typeFromHandle18, obj18 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 17)));
		object light8 = staticResourceExtension76.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton7, IconTintButton.TextColorProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(207, 17)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider26);
		iconTintButton7.SetBinding(IconTintButton.TextColorProperty, binding9);
		iconTintButton7.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton7);
		grid3.Children.Add(grid);
		grid2.SetValue(Grid.RowProperty, 2);
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(Grid.ColumnProperty, 0);
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(label2);
		slider.SetValue(Grid.ColumnProperty, 1);
		slider.SetValue(View.MarginProperty, new Thickness(1.0, 0.0));
		slider.ValueChanged += dataRecorderMapWithChartPage.slider_ValueChanged;
		slider.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(slider);
		label3.SetValue(Grid.ColumnProperty, 2);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(label3);
		grid3.Children.Add(grid2);
		sfCartesianChart.SetValue(Grid.RowProperty, 3);
		sfCartesianChart.SetValue(Grid.ColumnProperty, 0);
		sfCartesianChart.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		numericalAxis.SetValue(ChartAxis.NameProperty, "leftAxis");
		numericalAxis.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		numericalAxis.SetValue(NumericalAxis.RangePaddingProperty, NumericalPadding.None);
		staticResourceExtension17.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension77 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 5];
		array21[0] = chartAxisLabelStyle;
		array21[1] = numericalAxis;
		array21[2] = sfCartesianChart;
		array21[3] = grid3;
		array21[4] = dataRecorderMapWithChartPage;
		object obj19;
		xamlServiceProvider27.Add(typeFromHandle19, obj19 = new SimpleValueTargetProvider(array21, ChartLabelStyle.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(248, 29)));
		object obj20 = staticResourceExtension77.ProvideValue(xamlServiceProvider27);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.FontSizeProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? ((object)(double)obj20) : obj20);
		chartAxisLabelStyle.SetValue(ChartLabelStyle.LabelFormatProperty, "0.####");
		staticResourceExtension18.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension78 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 6];
		array22[0] = appThemeBindingExtension9;
		array22[1] = chartAxisLabelStyle;
		array22[2] = numericalAxis;
		array22[3] = sfCartesianChart;
		array22[4] = grid3;
		array22[5] = dataRecorderMapWithChartPage;
		object obj21;
		xamlServiceProvider28.Add(typeFromHandle20, obj21 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 29)));
		object dark9 = staticResourceExtension78.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension19.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension79 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 6];
		array23[0] = appThemeBindingExtension9;
		array23[1] = chartAxisLabelStyle;
		array23[2] = numericalAxis;
		array23[3] = sfCartesianChart;
		array23[4] = grid3;
		array23[5] = dataRecorderMapWithChartPage;
		object obj22;
		xamlServiceProvider29.Add(typeFromHandle21, obj22 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 29)));
		object light9 = staticResourceExtension79.ProvideValue(xamlServiceProvider29);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		xamlServiceProvider30.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(250, 29)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider30);
		chartAxisLabelStyle.SetBinding(ChartLabelStyle.TextColorProperty, binding10);
		numericalAxis.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle);
		staticResourceExtension20.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension80 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 6];
		array24[0] = appThemeBindingExtension10;
		array24[1] = chartLineStyle;
		array24[2] = numericalAxis;
		array24[3] = sfCartesianChart;
		array24[4] = grid3;
		array24[5] = dataRecorderMapWithChartPage;
		object obj23;
		xamlServiceProvider31.Add(typeFromHandle22, obj23 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(254, 49)));
		object dark10 = staticResourceExtension80.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension10.Dark = dark10;
		staticResourceExtension21.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension81 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 6];
		array25[0] = appThemeBindingExtension10;
		array25[1] = chartLineStyle;
		array25[2] = numericalAxis;
		array25[3] = sfCartesianChart;
		array25[4] = grid3;
		array25[5] = dataRecorderMapWithChartPage;
		object obj24;
		xamlServiceProvider32.Add(typeFromHandle23, obj24 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(254, 49)));
		object light10 = staticResourceExtension81.ProvideValue(xamlServiceProvider32);
		appThemeBindingExtension10.Light = light10;
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		xamlServiceProvider33.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle, ChartLineStyle.StrokeProperty));
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(254, 49)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider33);
		chartLineStyle.SetBinding(ChartLineStyle.StrokeProperty, binding11);
		chartLineStyle.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle);
		staticResourceExtension22.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension82 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 6];
		array26[0] = appThemeBindingExtension11;
		array26[1] = chartLineStyle2;
		array26[2] = numericalAxis;
		array26[3] = sfCartesianChart;
		array26[4] = grid3;
		array26[5] = dataRecorderMapWithChartPage;
		object obj25;
		xamlServiceProvider34.Add(typeFromHandle24, obj25 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 49)));
		object dark11 = staticResourceExtension82.ProvideValue(xamlServiceProvider34);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension23.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension83 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 6];
		array27[0] = appThemeBindingExtension11;
		array27[1] = chartLineStyle2;
		array27[2] = numericalAxis;
		array27[3] = sfCartesianChart;
		array27[4] = grid3;
		array27[5] = dataRecorderMapWithChartPage;
		object obj26;
		xamlServiceProvider35.Add(typeFromHandle25, obj26 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 49)));
		object light11 = staticResourceExtension83.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		xamlServiceProvider36.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle2, ChartLineStyle.StrokeProperty));
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 49)));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider36);
		chartLineStyle2.SetBinding(ChartLineStyle.StrokeProperty, binding12);
		chartLineStyle2.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle2);
		staticResourceExtension24.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension84 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 6];
		array28[0] = appThemeBindingExtension12;
		array28[1] = chartAxisTickStyle;
		array28[2] = numericalAxis;
		array28[3] = sfCartesianChart;
		array28[4] = grid3;
		array28[5] = dataRecorderMapWithChartPage;
		object obj27;
		xamlServiceProvider37.Add(typeFromHandle26, obj27 = new SimpleValueTargetProvider(array28, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(260, 53)));
		object dark12 = staticResourceExtension84.ProvideValue(xamlServiceProvider37);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension25.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension85 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 6];
		array29[0] = appThemeBindingExtension12;
		array29[1] = chartAxisTickStyle;
		array29[2] = numericalAxis;
		array29[3] = sfCartesianChart;
		array29[4] = grid3;
		array29[5] = dataRecorderMapWithChartPage;
		object obj28;
		xamlServiceProvider38.Add(typeFromHandle27, obj28 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(260, 53)));
		object light12 = staticResourceExtension85.ProvideValue(xamlServiceProvider38);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		xamlServiceProvider39.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(260, 53)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider39);
		chartAxisTickStyle.SetBinding(ChartAxisTickStyle.StrokeProperty, binding13);
		chartAxisTickStyle.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle);
		staticResourceExtension26.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension86 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 6];
		array30[0] = appThemeBindingExtension13;
		array30[1] = chartAxisTickStyle2;
		array30[2] = numericalAxis;
		array30[3] = sfCartesianChart;
		array30[4] = grid3;
		array30[5] = dataRecorderMapWithChartPage;
		object obj29;
		xamlServiceProvider40.Add(typeFromHandle28, obj29 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(263, 53)));
		object dark13 = staticResourceExtension86.ProvideValue(xamlServiceProvider40);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension27.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension87 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 6];
		array31[0] = appThemeBindingExtension13;
		array31[1] = chartAxisTickStyle2;
		array31[2] = numericalAxis;
		array31[3] = sfCartesianChart;
		array31[4] = grid3;
		array31[5] = dataRecorderMapWithChartPage;
		object obj30;
		xamlServiceProvider41.Add(typeFromHandle29, obj30 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(263, 53)));
		object light13 = staticResourceExtension87.ProvideValue(xamlServiceProvider41);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		xamlServiceProvider42.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle2, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(263, 53)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider42);
		chartAxisTickStyle2.SetBinding(ChartAxisTickStyle.StrokeProperty, binding14);
		chartAxisTickStyle2.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle2);
		staticResourceExtension28.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension88 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 6];
		array32[0] = appThemeBindingExtension14;
		array32[1] = chartLineStyle3;
		array32[2] = numericalAxis;
		array32[3] = sfCartesianChart;
		array32[4] = grid3;
		array32[5] = dataRecorderMapWithChartPage;
		object obj31;
		xamlServiceProvider43.Add(typeFromHandle30, obj31 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider43.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(266, 49)));
		object dark14 = staticResourceExtension88.ProvideValue(xamlServiceProvider43);
		appThemeBindingExtension14.Dark = dark14;
		staticResourceExtension29.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension89 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 6];
		array33[0] = appThemeBindingExtension14;
		array33[1] = chartLineStyle3;
		array33[2] = numericalAxis;
		array33[3] = sfCartesianChart;
		array33[4] = grid3;
		array33[5] = dataRecorderMapWithChartPage;
		object obj32;
		xamlServiceProvider44.Add(typeFromHandle31, obj32 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(266, 49)));
		object light14 = staticResourceExtension89.ProvideValue(xamlServiceProvider44);
		appThemeBindingExtension14.Light = light14;
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		xamlServiceProvider45.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle3, ChartLineStyle.StrokeProperty));
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(266, 49)));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider45);
		chartLineStyle3.SetBinding(ChartLineStyle.StrokeProperty, binding15);
		chartLineStyle3.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle3);
		sfCartesianChart.YAxes.Add(numericalAxis);
		numericalAxis2.SetValue(ChartAxis.NameProperty, "rightAxis");
		numericalAxis2.SetValue(ChartAxis.CrossesAtProperty, num);
		numericalAxis2.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis2.SetValue(ChartAxis.IsVisibleProperty, false);
		numericalAxis2.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		numericalAxis2.SetValue(NumericalAxis.RangePaddingProperty, NumericalPadding.None);
		staticResourceExtension30.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension90 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 5];
		array34[0] = chartAxisLabelStyle2;
		array34[1] = numericalAxis2;
		array34[2] = sfCartesianChart;
		array34[3] = grid3;
		array34[4] = dataRecorderMapWithChartPage;
		object obj33;
		xamlServiceProvider46.Add(typeFromHandle32, obj33 = new SimpleValueTargetProvider(array34, ChartLabelStyle.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(279, 29)));
		object obj34 = staticResourceExtension90.ProvideValue(xamlServiceProvider46);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.FontSizeProperty, (obj34 == null || !typeof(BindingBase).IsAssignableFrom(obj34.GetType())) ? ((object)(double)obj34) : obj34);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.LabelFormatProperty, "0.####");
		staticResourceExtension31.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension91 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 6];
		array35[0] = appThemeBindingExtension15;
		array35[1] = chartAxisLabelStyle2;
		array35[2] = numericalAxis2;
		array35[3] = sfCartesianChart;
		array35[4] = grid3;
		array35[5] = dataRecorderMapWithChartPage;
		object obj35;
		xamlServiceProvider47.Add(typeFromHandle33, obj35 = new SimpleValueTargetProvider(array35, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider47.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider47.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(281, 29)));
		object dark15 = staticResourceExtension91.ProvideValue(xamlServiceProvider47);
		appThemeBindingExtension15.Dark = dark15;
		staticResourceExtension32.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension92 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 6];
		array36[0] = appThemeBindingExtension15;
		array36[1] = chartAxisLabelStyle2;
		array36[2] = numericalAxis2;
		array36[3] = sfCartesianChart;
		array36[4] = grid3;
		array36[5] = dataRecorderMapWithChartPage;
		object obj36;
		xamlServiceProvider48.Add(typeFromHandle34, obj36 = new SimpleValueTargetProvider(array36, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider48.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(281, 29)));
		object light15 = staticResourceExtension92.ProvideValue(xamlServiceProvider48);
		appThemeBindingExtension15.Light = light15;
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		xamlServiceProvider49.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle2, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(281, 29)));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider49);
		chartAxisLabelStyle2.SetBinding(ChartLabelStyle.TextColorProperty, binding16);
		numericalAxis2.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle2);
		staticResourceExtension33.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension93 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array37 = new object[0 + 6];
		array37[0] = appThemeBindingExtension16;
		array37[1] = chartLineStyle4;
		array37[2] = numericalAxis2;
		array37[3] = sfCartesianChart;
		array37[4] = grid3;
		array37[5] = dataRecorderMapWithChartPage;
		object obj37;
		xamlServiceProvider50.Add(typeFromHandle35, obj37 = new SimpleValueTargetProvider(array37, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider50.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(285, 49)));
		object dark16 = staticResourceExtension93.ProvideValue(xamlServiceProvider50);
		appThemeBindingExtension16.Dark = dark16;
		staticResourceExtension34.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension94 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array38 = new object[0 + 6];
		array38[0] = appThemeBindingExtension16;
		array38[1] = chartLineStyle4;
		array38[2] = numericalAxis2;
		array38[3] = sfCartesianChart;
		array38[4] = grid3;
		array38[5] = dataRecorderMapWithChartPage;
		object obj38;
		xamlServiceProvider51.Add(typeFromHandle36, obj38 = new SimpleValueTargetProvider(array38, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider51.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider51.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider51.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(285, 49)));
		object light16 = staticResourceExtension94.ProvideValue(xamlServiceProvider51);
		appThemeBindingExtension16.Light = light16;
		XamlServiceProvider xamlServiceProvider52 = new XamlServiceProvider();
		xamlServiceProvider52.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle4, ChartLineStyle.StrokeProperty));
		xamlServiceProvider52.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(285, 49)));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider52);
		chartLineStyle4.SetBinding(ChartLineStyle.StrokeProperty, binding17);
		chartLineStyle4.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle4);
		staticResourceExtension35.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension95 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider53 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array39 = new object[0 + 6];
		array39[0] = appThemeBindingExtension17;
		array39[1] = chartLineStyle5;
		array39[2] = numericalAxis2;
		array39[3] = sfCartesianChart;
		array39[4] = grid3;
		array39[5] = dataRecorderMapWithChartPage;
		object obj39;
		xamlServiceProvider53.Add(typeFromHandle37, obj39 = new SimpleValueTargetProvider(array39, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider53.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider53.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider53.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 49)));
		object dark17 = staticResourceExtension95.ProvideValue(xamlServiceProvider53);
		appThemeBindingExtension17.Dark = dark17;
		staticResourceExtension36.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension96 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider54 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array40 = new object[0 + 6];
		array40[0] = appThemeBindingExtension17;
		array40[1] = chartLineStyle5;
		array40[2] = numericalAxis2;
		array40[3] = sfCartesianChart;
		array40[4] = grid3;
		array40[5] = dataRecorderMapWithChartPage;
		object obj40;
		xamlServiceProvider54.Add(typeFromHandle38, obj40 = new SimpleValueTargetProvider(array40, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider54.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider54.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider54.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 49)));
		object light17 = staticResourceExtension96.ProvideValue(xamlServiceProvider54);
		appThemeBindingExtension17.Light = light17;
		XamlServiceProvider xamlServiceProvider55 = new XamlServiceProvider();
		xamlServiceProvider55.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle5, ChartLineStyle.StrokeProperty));
		xamlServiceProvider55.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(288, 49)));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider55);
		chartLineStyle5.SetBinding(ChartLineStyle.StrokeProperty, binding18);
		chartLineStyle5.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle5);
		staticResourceExtension37.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension97 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider56 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IProvideValueTarget);
		object[] array41 = new object[0 + 6];
		array41[0] = appThemeBindingExtension18;
		array41[1] = chartAxisTickStyle3;
		array41[2] = numericalAxis2;
		array41[3] = sfCartesianChart;
		array41[4] = grid3;
		array41[5] = dataRecorderMapWithChartPage;
		object obj41;
		xamlServiceProvider56.Add(typeFromHandle39, obj41 = new SimpleValueTargetProvider(array41, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider56.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider56.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider56.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(291, 53)));
		object dark18 = staticResourceExtension97.ProvideValue(xamlServiceProvider56);
		appThemeBindingExtension18.Dark = dark18;
		staticResourceExtension38.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension98 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider57 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IProvideValueTarget);
		object[] array42 = new object[0 + 6];
		array42[0] = appThemeBindingExtension18;
		array42[1] = chartAxisTickStyle3;
		array42[2] = numericalAxis2;
		array42[3] = sfCartesianChart;
		array42[4] = grid3;
		array42[5] = dataRecorderMapWithChartPage;
		object obj42;
		xamlServiceProvider57.Add(typeFromHandle40, obj42 = new SimpleValueTargetProvider(array42, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider57.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider57.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider57.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(291, 53)));
		object light18 = staticResourceExtension98.ProvideValue(xamlServiceProvider57);
		appThemeBindingExtension18.Light = light18;
		XamlServiceProvider xamlServiceProvider58 = new XamlServiceProvider();
		xamlServiceProvider58.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle3, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider58.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(291, 53)));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider58);
		chartAxisTickStyle3.SetBinding(ChartAxisTickStyle.StrokeProperty, binding19);
		chartAxisTickStyle3.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle3);
		staticResourceExtension39.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension99 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider59 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array43 = new object[0 + 6];
		array43[0] = appThemeBindingExtension19;
		array43[1] = chartAxisTickStyle4;
		array43[2] = numericalAxis2;
		array43[3] = sfCartesianChart;
		array43[4] = grid3;
		array43[5] = dataRecorderMapWithChartPage;
		object obj43;
		xamlServiceProvider59.Add(typeFromHandle41, obj43 = new SimpleValueTargetProvider(array43, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider59.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider59.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider59.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(294, 53)));
		object dark19 = staticResourceExtension99.ProvideValue(xamlServiceProvider59);
		appThemeBindingExtension19.Dark = dark19;
		staticResourceExtension40.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension100 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider60 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IProvideValueTarget);
		object[] array44 = new object[0 + 6];
		array44[0] = appThemeBindingExtension19;
		array44[1] = chartAxisTickStyle4;
		array44[2] = numericalAxis2;
		array44[3] = sfCartesianChart;
		array44[4] = grid3;
		array44[5] = dataRecorderMapWithChartPage;
		object obj44;
		xamlServiceProvider60.Add(typeFromHandle42, obj44 = new SimpleValueTargetProvider(array44, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider60.Add(typeof(IReferenceProvider), obj44);
		xamlServiceProvider60.Add(typeof(IRootObjectProvider), obj44);
		xamlServiceProvider60.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(294, 53)));
		object light19 = staticResourceExtension100.ProvideValue(xamlServiceProvider60);
		appThemeBindingExtension19.Light = light19;
		XamlServiceProvider xamlServiceProvider61 = new XamlServiceProvider();
		xamlServiceProvider61.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle4, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider61.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(294, 53)));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider61);
		chartAxisTickStyle4.SetBinding(ChartAxisTickStyle.StrokeProperty, binding20);
		chartAxisTickStyle4.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle4);
		staticResourceExtension41.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension101 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider62 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array45 = new object[0 + 6];
		array45[0] = appThemeBindingExtension20;
		array45[1] = chartLineStyle6;
		array45[2] = numericalAxis2;
		array45[3] = sfCartesianChart;
		array45[4] = grid3;
		array45[5] = dataRecorderMapWithChartPage;
		object obj45;
		xamlServiceProvider62.Add(typeFromHandle43, obj45 = new SimpleValueTargetProvider(array45, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider62.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider62.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider62.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(297, 49)));
		object dark20 = staticResourceExtension101.ProvideValue(xamlServiceProvider62);
		appThemeBindingExtension20.Dark = dark20;
		staticResourceExtension42.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension102 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider63 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array46 = new object[0 + 6];
		array46[0] = appThemeBindingExtension20;
		array46[1] = chartLineStyle6;
		array46[2] = numericalAxis2;
		array46[3] = sfCartesianChart;
		array46[4] = grid3;
		array46[5] = dataRecorderMapWithChartPage;
		object obj46;
		xamlServiceProvider63.Add(typeFromHandle44, obj46 = new SimpleValueTargetProvider(array46, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider63.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider63.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider63.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(297, 49)));
		object light20 = staticResourceExtension102.ProvideValue(xamlServiceProvider63);
		appThemeBindingExtension20.Light = light20;
		XamlServiceProvider xamlServiceProvider64 = new XamlServiceProvider();
		xamlServiceProvider64.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle6, ChartLineStyle.StrokeProperty));
		xamlServiceProvider64.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(297, 49)));
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider64);
		chartLineStyle6.SetBinding(ChartLineStyle.StrokeProperty, binding21);
		chartLineStyle6.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis2.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle6);
		sfCartesianChart.YAxes.Add(numericalAxis2);
		numericalAxis3.SetValue(ChartAxis.EnableAutoIntervalOnZoomingProperty, true);
		numericalAxis3.LabelCreated += dataRecorderMapWithChartPage.NumericalAxis_LabelCreated;
		staticResourceExtension43.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension103 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider65 = new XamlServiceProvider();
		Type? typeFromHandle45 = typeof(IProvideValueTarget);
		object[] array47 = new object[0 + 6];
		array47[0] = appThemeBindingExtension21;
		array47[1] = chartLineStyle7;
		array47[2] = numericalAxis3;
		array47[3] = sfCartesianChart;
		array47[4] = grid3;
		array47[5] = dataRecorderMapWithChartPage;
		object obj47;
		xamlServiceProvider65.Add(typeFromHandle45, obj47 = new SimpleValueTargetProvider(array47, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider65.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider65.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider65.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(308, 49)));
		object dark21 = staticResourceExtension103.ProvideValue(xamlServiceProvider65);
		appThemeBindingExtension21.Dark = dark21;
		staticResourceExtension44.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension104 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider66 = new XamlServiceProvider();
		Type? typeFromHandle46 = typeof(IProvideValueTarget);
		object[] array48 = new object[0 + 6];
		array48[0] = appThemeBindingExtension21;
		array48[1] = chartLineStyle7;
		array48[2] = numericalAxis3;
		array48[3] = sfCartesianChart;
		array48[4] = grid3;
		array48[5] = dataRecorderMapWithChartPage;
		object obj48;
		xamlServiceProvider66.Add(typeFromHandle46, obj48 = new SimpleValueTargetProvider(array48, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider66.Add(typeof(IReferenceProvider), obj48);
		xamlServiceProvider66.Add(typeof(IRootObjectProvider), obj48);
		xamlServiceProvider66.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(308, 49)));
		object light21 = staticResourceExtension104.ProvideValue(xamlServiceProvider66);
		appThemeBindingExtension21.Light = light21;
		XamlServiceProvider xamlServiceProvider67 = new XamlServiceProvider();
		xamlServiceProvider67.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle7, ChartLineStyle.StrokeProperty));
		xamlServiceProvider67.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(308, 49)));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension21).ProvideValue((IServiceProvider)xamlServiceProvider67);
		chartLineStyle7.SetBinding(ChartLineStyle.StrokeProperty, binding22);
		chartLineStyle7.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis3.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle7);
		staticResourceExtension45.Key = "TinyFontSize";
		StaticResourceExtension staticResourceExtension105 = new StaticResourceExtension
		{
			Key = "TinyFontSize"
		};
		XamlServiceProvider xamlServiceProvider68 = new XamlServiceProvider();
		Type? typeFromHandle47 = typeof(IProvideValueTarget);
		object[] array49 = new object[0 + 5];
		array49[0] = chartAxisLabelStyle3;
		array49[1] = numericalAxis3;
		array49[2] = sfCartesianChart;
		array49[3] = grid3;
		array49[4] = dataRecorderMapWithChartPage;
		object obj49;
		xamlServiceProvider68.Add(typeFromHandle47, obj49 = new SimpleValueTargetProvider(array49, ChartLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider68.Add(typeof(IReferenceProvider), obj49);
		xamlServiceProvider68.Add(typeof(IRootObjectProvider), obj49);
		xamlServiceProvider68.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(311, 54)));
		object obj50 = staticResourceExtension105.ProvideValue(xamlServiceProvider68);
		chartAxisLabelStyle3.SetValue(ChartLabelStyle.FontSizeProperty, (obj50 == null || !typeof(BindingBase).IsAssignableFrom(obj50.GetType())) ? ((object)(double)obj50) : obj50);
		staticResourceExtension46.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension106 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider69 = new XamlServiceProvider();
		Type? typeFromHandle48 = typeof(IProvideValueTarget);
		object[] array50 = new object[0 + 6];
		array50[0] = appThemeBindingExtension22;
		array50[1] = chartAxisLabelStyle3;
		array50[2] = numericalAxis3;
		array50[3] = sfCartesianChart;
		array50[4] = grid3;
		array50[5] = dataRecorderMapWithChartPage;
		object obj51;
		xamlServiceProvider69.Add(typeFromHandle48, obj51 = new SimpleValueTargetProvider(array50, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider69.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider69.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider69.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(311, 95)));
		object dark22 = staticResourceExtension106.ProvideValue(xamlServiceProvider69);
		appThemeBindingExtension22.Dark = dark22;
		staticResourceExtension47.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension107 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider70 = new XamlServiceProvider();
		Type? typeFromHandle49 = typeof(IProvideValueTarget);
		object[] array51 = new object[0 + 6];
		array51[0] = appThemeBindingExtension22;
		array51[1] = chartAxisLabelStyle3;
		array51[2] = numericalAxis3;
		array51[3] = sfCartesianChart;
		array51[4] = grid3;
		array51[5] = dataRecorderMapWithChartPage;
		object obj52;
		xamlServiceProvider70.Add(typeFromHandle49, obj52 = new SimpleValueTargetProvider(array51, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider70.Add(typeof(IReferenceProvider), obj52);
		xamlServiceProvider70.Add(typeof(IRootObjectProvider), obj52);
		xamlServiceProvider70.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(311, 95)));
		object light22 = staticResourceExtension107.ProvideValue(xamlServiceProvider70);
		appThemeBindingExtension22.Light = light22;
		XamlServiceProvider xamlServiceProvider71 = new XamlServiceProvider();
		xamlServiceProvider71.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle3, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider71.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(311, 95)));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider71);
		chartAxisLabelStyle3.SetBinding(ChartLabelStyle.TextColorProperty, binding23);
		numericalAxis3.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle3);
		staticResourceExtension48.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension108 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider72 = new XamlServiceProvider();
		Type? typeFromHandle50 = typeof(IProvideValueTarget);
		object[] array52 = new object[0 + 6];
		array52[0] = appThemeBindingExtension23;
		array52[1] = chartLineStyle8;
		array52[2] = numericalAxis3;
		array52[3] = sfCartesianChart;
		array52[4] = grid3;
		array52[5] = dataRecorderMapWithChartPage;
		object obj53;
		xamlServiceProvider72.Add(typeFromHandle50, obj53 = new SimpleValueTargetProvider(array52, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider72.Add(typeof(IReferenceProvider), obj53);
		xamlServiceProvider72.Add(typeof(IRootObjectProvider), obj53);
		xamlServiceProvider72.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(314, 49)));
		object dark23 = staticResourceExtension108.ProvideValue(xamlServiceProvider72);
		appThemeBindingExtension23.Dark = dark23;
		staticResourceExtension49.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension109 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider73 = new XamlServiceProvider();
		Type? typeFromHandle51 = typeof(IProvideValueTarget);
		object[] array53 = new object[0 + 6];
		array53[0] = appThemeBindingExtension23;
		array53[1] = chartLineStyle8;
		array53[2] = numericalAxis3;
		array53[3] = sfCartesianChart;
		array53[4] = grid3;
		array53[5] = dataRecorderMapWithChartPage;
		object obj54;
		xamlServiceProvider73.Add(typeFromHandle51, obj54 = new SimpleValueTargetProvider(array53, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider73.Add(typeof(IReferenceProvider), obj54);
		xamlServiceProvider73.Add(typeof(IRootObjectProvider), obj54);
		xamlServiceProvider73.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(314, 49)));
		object light23 = staticResourceExtension109.ProvideValue(xamlServiceProvider73);
		appThemeBindingExtension23.Light = light23;
		XamlServiceProvider xamlServiceProvider74 = new XamlServiceProvider();
		xamlServiceProvider74.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle8, ChartLineStyle.StrokeProperty));
		xamlServiceProvider74.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(314, 49)));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension23).ProvideValue((IServiceProvider)xamlServiceProvider74);
		chartLineStyle8.SetBinding(ChartLineStyle.StrokeProperty, binding24);
		chartLineStyle8.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle8);
		staticResourceExtension50.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension110 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider75 = new XamlServiceProvider();
		Type? typeFromHandle52 = typeof(IProvideValueTarget);
		object[] array54 = new object[0 + 6];
		array54[0] = appThemeBindingExtension24;
		array54[1] = chartLineStyle9;
		array54[2] = numericalAxis3;
		array54[3] = sfCartesianChart;
		array54[4] = grid3;
		array54[5] = dataRecorderMapWithChartPage;
		object obj55;
		xamlServiceProvider75.Add(typeFromHandle52, obj55 = new SimpleValueTargetProvider(array54, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider75.Add(typeof(IReferenceProvider), obj55);
		xamlServiceProvider75.Add(typeof(IRootObjectProvider), obj55);
		xamlServiceProvider75.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(317, 49)));
		object dark24 = staticResourceExtension110.ProvideValue(xamlServiceProvider75);
		appThemeBindingExtension24.Dark = dark24;
		staticResourceExtension51.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension111 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider76 = new XamlServiceProvider();
		Type? typeFromHandle53 = typeof(IProvideValueTarget);
		object[] array55 = new object[0 + 6];
		array55[0] = appThemeBindingExtension24;
		array55[1] = chartLineStyle9;
		array55[2] = numericalAxis3;
		array55[3] = sfCartesianChart;
		array55[4] = grid3;
		array55[5] = dataRecorderMapWithChartPage;
		object obj56;
		xamlServiceProvider76.Add(typeFromHandle53, obj56 = new SimpleValueTargetProvider(array55, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider76.Add(typeof(IReferenceProvider), obj56);
		xamlServiceProvider76.Add(typeof(IRootObjectProvider), obj56);
		xamlServiceProvider76.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(317, 49)));
		object light24 = staticResourceExtension111.ProvideValue(xamlServiceProvider76);
		appThemeBindingExtension24.Light = light24;
		XamlServiceProvider xamlServiceProvider77 = new XamlServiceProvider();
		xamlServiceProvider77.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle9, ChartLineStyle.StrokeProperty));
		xamlServiceProvider77.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(317, 49)));
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension24).ProvideValue((IServiceProvider)xamlServiceProvider77);
		chartLineStyle9.SetBinding(ChartLineStyle.StrokeProperty, binding25);
		chartLineStyle9.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle9);
		staticResourceExtension52.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension112 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider78 = new XamlServiceProvider();
		Type? typeFromHandle54 = typeof(IProvideValueTarget);
		object[] array56 = new object[0 + 6];
		array56[0] = appThemeBindingExtension25;
		array56[1] = chartAxisTickStyle5;
		array56[2] = numericalAxis3;
		array56[3] = sfCartesianChart;
		array56[4] = grid3;
		array56[5] = dataRecorderMapWithChartPage;
		object obj57;
		xamlServiceProvider78.Add(typeFromHandle54, obj57 = new SimpleValueTargetProvider(array56, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider78.Add(typeof(IReferenceProvider), obj57);
		xamlServiceProvider78.Add(typeof(IRootObjectProvider), obj57);
		xamlServiceProvider78.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(320, 53)));
		object dark25 = staticResourceExtension112.ProvideValue(xamlServiceProvider78);
		appThemeBindingExtension25.Dark = dark25;
		staticResourceExtension53.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension113 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider79 = new XamlServiceProvider();
		Type? typeFromHandle55 = typeof(IProvideValueTarget);
		object[] array57 = new object[0 + 6];
		array57[0] = appThemeBindingExtension25;
		array57[1] = chartAxisTickStyle5;
		array57[2] = numericalAxis3;
		array57[3] = sfCartesianChart;
		array57[4] = grid3;
		array57[5] = dataRecorderMapWithChartPage;
		object obj58;
		xamlServiceProvider79.Add(typeFromHandle55, obj58 = new SimpleValueTargetProvider(array57, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider79.Add(typeof(IReferenceProvider), obj58);
		xamlServiceProvider79.Add(typeof(IRootObjectProvider), obj58);
		xamlServiceProvider79.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(320, 53)));
		object light25 = staticResourceExtension113.ProvideValue(xamlServiceProvider79);
		appThemeBindingExtension25.Light = light25;
		XamlServiceProvider xamlServiceProvider80 = new XamlServiceProvider();
		xamlServiceProvider80.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle5, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider80.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(320, 53)));
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension25).ProvideValue((IServiceProvider)xamlServiceProvider80);
		chartAxisTickStyle5.SetBinding(ChartAxisTickStyle.StrokeProperty, binding26);
		chartAxisTickStyle5.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle5);
		staticResourceExtension54.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension114 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider81 = new XamlServiceProvider();
		Type? typeFromHandle56 = typeof(IProvideValueTarget);
		object[] array58 = new object[0 + 6];
		array58[0] = appThemeBindingExtension26;
		array58[1] = chartAxisTickStyle6;
		array58[2] = numericalAxis3;
		array58[3] = sfCartesianChart;
		array58[4] = grid3;
		array58[5] = dataRecorderMapWithChartPage;
		object obj59;
		xamlServiceProvider81.Add(typeFromHandle56, obj59 = new SimpleValueTargetProvider(array58, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider81.Add(typeof(IReferenceProvider), obj59);
		xamlServiceProvider81.Add(typeof(IRootObjectProvider), obj59);
		xamlServiceProvider81.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(323, 53)));
		object dark26 = staticResourceExtension114.ProvideValue(xamlServiceProvider81);
		appThemeBindingExtension26.Dark = dark26;
		staticResourceExtension55.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension115 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider82 = new XamlServiceProvider();
		Type? typeFromHandle57 = typeof(IProvideValueTarget);
		object[] array59 = new object[0 + 6];
		array59[0] = appThemeBindingExtension26;
		array59[1] = chartAxisTickStyle6;
		array59[2] = numericalAxis3;
		array59[3] = sfCartesianChart;
		array59[4] = grid3;
		array59[5] = dataRecorderMapWithChartPage;
		object obj60;
		xamlServiceProvider82.Add(typeFromHandle57, obj60 = new SimpleValueTargetProvider(array59, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider82.Add(typeof(IReferenceProvider), obj60);
		xamlServiceProvider82.Add(typeof(IRootObjectProvider), obj60);
		xamlServiceProvider82.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(323, 53)));
		object light26 = staticResourceExtension115.ProvideValue(xamlServiceProvider82);
		appThemeBindingExtension26.Light = light26;
		XamlServiceProvider xamlServiceProvider83 = new XamlServiceProvider();
		xamlServiceProvider83.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle6, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider83.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(323, 53)));
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension26).ProvideValue((IServiceProvider)xamlServiceProvider83);
		chartAxisTickStyle6.SetBinding(ChartAxisTickStyle.StrokeProperty, binding27);
		chartAxisTickStyle6.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis3.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle6);
		sfCartesianChart.XAxes.Add(numericalAxis3);
		chartLegend.LegendItemCreated += dataRecorderMapWithChartPage.legend_LegendItemCreated;
		chartLegend.SetValue(ChartLegend.PlacementProperty, LegendPlacement.Bottom);
		chartLegend.SetValue(ChartLegend.ToggleSeriesVisibilityProperty, true);
		staticResourceExtension56.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension116 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider84 = new XamlServiceProvider();
		Type? typeFromHandle58 = typeof(IProvideValueTarget);
		object[] array60 = new object[0 + 5];
		array60[0] = chartLegendLabelStyle;
		array60[1] = chartLegend;
		array60[2] = sfCartesianChart;
		array60[3] = grid3;
		array60[4] = dataRecorderMapWithChartPage;
		object obj61;
		xamlServiceProvider84.Add(typeFromHandle58, obj61 = new SimpleValueTargetProvider(array60, ChartLegendLabelStyle.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider84.Add(typeof(IReferenceProvider), obj61);
		xamlServiceProvider84.Add(typeof(IRootObjectProvider), obj61);
		xamlServiceProvider84.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 56)));
		object obj62 = staticResourceExtension116.ProvideValue(xamlServiceProvider84);
		chartLegendLabelStyle.SetValue(ChartLegendLabelStyle.FontSizeProperty, (obj62 == null || !typeof(BindingBase).IsAssignableFrom(obj62.GetType())) ? ((object)(double)obj62) : obj62);
		staticResourceExtension57.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension117 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider85 = new XamlServiceProvider();
		Type? typeFromHandle59 = typeof(IProvideValueTarget);
		object[] array61 = new object[0 + 6];
		array61[0] = appThemeBindingExtension27;
		array61[1] = chartLegendLabelStyle;
		array61[2] = chartLegend;
		array61[3] = sfCartesianChart;
		array61[4] = grid3;
		array61[5] = dataRecorderMapWithChartPage;
		object obj63;
		xamlServiceProvider85.Add(typeFromHandle59, obj63 = new SimpleValueTargetProvider(array61, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider85.Add(typeof(IReferenceProvider), obj63);
		xamlServiceProvider85.Add(typeof(IRootObjectProvider), obj63);
		xamlServiceProvider85.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 99)));
		object dark27 = staticResourceExtension117.ProvideValue(xamlServiceProvider85);
		appThemeBindingExtension27.Dark = dark27;
		staticResourceExtension58.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension118 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider86 = new XamlServiceProvider();
		Type? typeFromHandle60 = typeof(IProvideValueTarget);
		object[] array62 = new object[0 + 6];
		array62[0] = appThemeBindingExtension27;
		array62[1] = chartLegendLabelStyle;
		array62[2] = chartLegend;
		array62[3] = sfCartesianChart;
		array62[4] = grid3;
		array62[5] = dataRecorderMapWithChartPage;
		object obj64;
		xamlServiceProvider86.Add(typeFromHandle60, obj64 = new SimpleValueTargetProvider(array62, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider86.Add(typeof(IReferenceProvider), obj64);
		xamlServiceProvider86.Add(typeof(IRootObjectProvider), obj64);
		xamlServiceProvider86.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 99)));
		object light27 = staticResourceExtension118.ProvideValue(xamlServiceProvider86);
		appThemeBindingExtension27.Light = light27;
		XamlServiceProvider xamlServiceProvider87 = new XamlServiceProvider();
		xamlServiceProvider87.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLegendLabelStyle, ChartLegendLabelStyle.TextColorProperty));
		xamlServiceProvider87.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(335, 99)));
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension27).ProvideValue((IServiceProvider)xamlServiceProvider87);
		chartLegendLabelStyle.SetBinding(ChartLegendLabelStyle.TextColorProperty, binding28);
		chartLegend.SetValue(ChartLegend.LabelStyleProperty, chartLegendLabelStyle);
		sfCartesianChart.SetValue(ChartBase.LegendProperty, chartLegend);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnableDirectionalZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePanningProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.EnablePinchZoomingProperty, true);
		chartZoomPanBehavior.SetValue(ChartZoomPanBehavior.ZoomModeProperty, ZoomMode.X);
		sfCartesianChart.SetValue(SfCartesianChart.ZoomPanBehaviorProperty, chartZoomPanBehavior);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ActivationModeProperty, ChartTrackballActivationMode.LongPress);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.DisplayModeProperty, LabelDisplayMode.FloatAllPoints);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLabelProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLineProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowMarkersProperty, true);
		staticResourceExtension59.Key = "DarkChartLineSecondary";
		StaticResourceExtension staticResourceExtension119 = new StaticResourceExtension
		{
			Key = "DarkChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider88 = new XamlServiceProvider();
		Type? typeFromHandle61 = typeof(IProvideValueTarget);
		object[] array63 = new object[0 + 6];
		array63[0] = appThemeBindingExtension28;
		array63[1] = chartLineStyle10;
		array63[2] = chartTrackballBehavior;
		array63[3] = sfCartesianChart;
		array63[4] = grid3;
		array63[5] = dataRecorderMapWithChartPage;
		object obj65;
		xamlServiceProvider88.Add(typeFromHandle61, obj65 = new SimpleValueTargetProvider(array63, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider88.Add(typeof(IReferenceProvider), obj65);
		xamlServiceProvider88.Add(typeof(IRootObjectProvider), obj65);
		xamlServiceProvider88.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(356, 49)));
		object dark28 = staticResourceExtension119.ProvideValue(xamlServiceProvider88);
		appThemeBindingExtension28.Dark = dark28;
		staticResourceExtension60.Key = "LightChartLineSecondary";
		StaticResourceExtension staticResourceExtension120 = new StaticResourceExtension
		{
			Key = "LightChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider89 = new XamlServiceProvider();
		Type? typeFromHandle62 = typeof(IProvideValueTarget);
		object[] array64 = new object[0 + 6];
		array64[0] = appThemeBindingExtension28;
		array64[1] = chartLineStyle10;
		array64[2] = chartTrackballBehavior;
		array64[3] = sfCartesianChart;
		array64[4] = grid3;
		array64[5] = dataRecorderMapWithChartPage;
		object obj66;
		xamlServiceProvider89.Add(typeFromHandle62, obj66 = new SimpleValueTargetProvider(array64, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecorderMapWithChartPage));
		xamlServiceProvider89.Add(typeof(IReferenceProvider), obj66);
		xamlServiceProvider89.Add(typeof(IRootObjectProvider), obj66);
		xamlServiceProvider89.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(356, 49)));
		object light28 = staticResourceExtension120.ProvideValue(xamlServiceProvider89);
		appThemeBindingExtension28.Light = light28;
		XamlServiceProvider xamlServiceProvider90 = new XamlServiceProvider();
		xamlServiceProvider90.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle10, ChartLineStyle.StrokeProperty));
		xamlServiceProvider90.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(356, 49)));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension28).ProvideValue((IServiceProvider)xamlServiceProvider90);
		chartLineStyle10.SetBinding(ChartLineStyle.StrokeProperty, binding29);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.LineStyleProperty, chartLineStyle10);
		sfCartesianChart.SetValue(SfCartesianChart.TrackballBehaviorProperty, chartTrackballBehavior);
		grid3.Children.Add(sfCartesianChart);
		collectionView.SetValue(Grid.RowProperty, 3);
		collectionView.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		grid3.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(Grid.RowSpanProperty, 4);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("false"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid3.Children.Add(activityFrame);
		dataRecorderMapWithChartPage.SetValue(ContentPage.ContentProperty, grid3);
	}
}
