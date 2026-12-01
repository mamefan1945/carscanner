package defpackage;

import android.app.Activity;
import android.app.Application;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.graphics.Rect;
import android.os.Build;
import android.os.Bundle;
import android.text.TextUtils;
import android.view.DisplayCutout;
import android.view.View;
import android.view.Window;
import android.view.WindowInsets;
import com.google.android.ump.ConsentDebugSettings;
import com.google.android.ump.ConsentRequestParameters;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zh3 {
    public final Application a;
    public final hp2 b;

    public zh3(Application application, hp2 hp2Var) {
        this.a = application;
        this.b = hp2Var;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r4v10, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r4v8, types: [java.util.List] */
    /* JADX WARN: Type inference failed for: r4v9, types: [java.util.List] */
    public final v13 a(Activity activity, ConsentRequestParameters consentRequestParameters) throws xb3 {
        Bundle bundle;
        List list;
        PackageInfo packageInfo;
        ConsentDebugSettings consentDebugSettings = consentRequestParameters.getConsentDebugSettings();
        Application application = this.a;
        if (consentDebugSettings == null) {
            consentDebugSettings = new ConsentDebugSettings.Builder(application).build();
        }
        v13 v13Var = new v13();
        v13Var.zzf = Collections.EMPTY_MAP;
        v13Var.zzj = Collections.EMPTY_LIST;
        String strZza = consentRequestParameters.zza();
        if (TextUtils.isEmpty(strZza)) {
            try {
                bundle = application.getPackageManager().getApplicationInfo(application.getPackageName(), 128).metaData;
            } catch (PackageManager.NameNotFoundException unused) {
                bundle = null;
            }
            if (bundle != null) {
                strZza = bundle.getString("com.google.android.gms.ads.APPLICATION_ID");
            }
            if (TextUtils.isEmpty(strZza)) {
                throw new xb3(3, "The UMP SDK requires a valid application ID in your AndroidManifest.xml through a com.google.android.gms.ads.APPLICATION_ID meta-data tag.\nExample AndroidManifest:\n    <meta-data\n        android:name=\"com.google.android.gms.ads.APPLICATION_ID\"\n        android:value=\"ca-app-pub-0000000000000000~0000000000\">");
            }
        }
        v13Var.zza = strZza;
        if (consentDebugSettings.isTestDevice()) {
            ArrayList arrayList = new ArrayList();
            int debugGeography = consentDebugSettings.getDebugGeography();
            if (debugGeography == 1) {
                arrayList.add(w03.zzc);
            } else if (debugGeography == 2) {
                arrayList.add(w03.zzf);
            } else if (debugGeography == 3) {
                arrayList.add(w03.zzd);
            } else if (debugGeography == 4) {
                arrayList.add(w03.zze);
            }
            arrayList.add(w03.zzg);
            list = arrayList;
        } else {
            list = Collections.EMPTY_LIST;
        }
        v13Var.zzj = list;
        v13Var.zzf = this.b.a();
        v13Var.zze = Boolean.valueOf(consentRequestParameters.isTagForUnderAgeOfConsent());
        v13Var.zzd = Locale.getDefault().toLanguageTag();
        z03 z03Var = new z03();
        z03Var.zzc = 1;
        int i = Build.VERSION.SDK_INT;
        z03Var.zzb = Integer.valueOf(i);
        z03Var.zza = Build.MODEL;
        z03Var.zzc = 2;
        v13Var.zzc = z03Var;
        Configuration configuration = application.getResources().getConfiguration();
        application.getResources().getConfiguration();
        o13 o13Var = new o13();
        ?? arrayList2 = Collections.EMPTY_LIST;
        o13Var.zzd = arrayList2;
        o13Var.zza = Integer.valueOf(configuration.screenWidthDp);
        o13Var.zzb = Integer.valueOf(configuration.screenHeightDp);
        o13Var.zzc = Double.valueOf(application.getResources().getDisplayMetrics().density);
        if (i >= 28) {
            Window window = activity == null ? null : activity.getWindow();
            View decorView = window == null ? null : window.getDecorView();
            WindowInsets rootWindowInsets = decorView == null ? null : decorView.getRootWindowInsets();
            DisplayCutout displayCutout = rootWindowInsets == null ? null : rootWindowInsets.getDisplayCutout();
            if (displayCutout != null) {
                displayCutout.getSafeInsetBottom();
                arrayList2 = new ArrayList();
                for (Rect rect : displayCutout.getBoundingRects()) {
                    if (rect != null) {
                        f13 f13Var = new f13();
                        f13Var.zzb = Integer.valueOf(rect.left);
                        f13Var.zzc = Integer.valueOf(rect.right);
                        f13Var.zza = Integer.valueOf(rect.top);
                        f13Var.zzd = Integer.valueOf(rect.bottom);
                        arrayList2.add(f13Var);
                    }
                }
            }
        }
        o13Var.zzd = arrayList2;
        v13Var.zzg = o13Var;
        try {
            packageInfo = application.getPackageManager().getPackageInfo(application.getPackageName(), 0);
        } catch (PackageManager.NameNotFoundException unused2) {
            packageInfo = null;
        }
        r03 r03Var = new r03();
        r03Var.zza = application.getPackageName();
        CharSequence applicationLabel = application.getPackageManager().getApplicationLabel(application.getApplicationInfo());
        r03Var.zzb = applicationLabel != null ? applicationLabel.toString() : null;
        if (packageInfo != null) {
            r03Var.zzc = Long.toString(Build.VERSION.SDK_INT >= 28 ? packageInfo.getLongVersionCode() : packageInfo.versionCode);
        }
        v13Var.zzh = r03Var;
        s13 s13Var = new s13();
        s13Var.zza = "4.0.0";
        v13Var.zzi = s13Var;
        v13Var.zzb = consentRequestParameters.getConsentSyncId();
        return v13Var;
    }
}
