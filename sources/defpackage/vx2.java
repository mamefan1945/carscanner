package defpackage;

import android.app.ActivityManager;
import android.content.Context;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.os.Binder;
import android.os.Build;
import android.os.Handler;
import android.os.Process;
import android.text.TextUtils;
import android.webkit.WebView;
import com.google.android.gms.common.GoogleApiAvailabilityLight;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.util.ArrayList;
import java.util.LinkedList;
import java.util.Locale;
import java.util.WeakHashMap;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vx2 implements xx2 {
    public static final Object g = new Object();
    public static Boolean h;
    public static xx2 zza;
    public final Context a;
    public final ExecutorService b;
    public final sa2 c;
    public final PackageInfo d;
    public final String e;
    public final String f;

    /* JADX WARN: Code duplicated, block: B:11:0x0042  */
    public vx2(Context context, sa2 sa2Var) {
        PackageInfo packageInfoB;
        String country;
        new WeakHashMap();
        this.b = Executors.unconfigurableExecutorService(Executors.newCachedThreadPool());
        new AtomicBoolean();
        context = context.getApplicationContext() != null ? context.getApplicationContext() : context;
        this.a = context;
        this.c = sa2Var;
        String string = null;
        if (((Boolean) rs2.d.c.a(ns2.zzhJ)).booleanValue()) {
            Handler handler = ea3.zza;
            if (context == null || context.getApplicationInfo() == null) {
                packageInfoB = null;
            } else {
                try {
                    packageInfoB = hi2.a(context).b(0, context.getApplicationInfo().packageName);
                } catch (PackageManager.NameNotFoundException unused) {
                    packageInfoB = null;
                }
            }
        } else {
            packageInfoB = null;
        }
        this.d = packageInfoB;
        js2 js2Var = ns2.zzhH;
        rs2 rs2Var = rs2.d;
        if (((Boolean) rs2Var.c.a(js2Var)).booleanValue()) {
            Handler handler2 = ea3.zza;
            country = Locale.getDefault().getCountry();
        } else {
            country = "unknown";
        }
        this.e = country;
        if (((Boolean) rs2Var.c.a(js2Var)).booleanValue()) {
            Context context2 = this.a;
            Handler handler3 = ea3.zza;
            if (context2 != null) {
                try {
                    PackageInfo packageInfoB2 = hi2.a(context2).b(128, "com.android.vending");
                    if (packageInfoB2 != null) {
                        string = Integer.toString(packageInfoB2.versionCode);
                    }
                } catch (PackageManager.NameNotFoundException unused2) {
                }
            }
        } else {
            string = "unknown";
        }
        this.f = string;
    }

    public static xx2 a(Context context) {
        xx2 wx2Var;
        synchronized (g) {
            try {
                wx2Var = zza;
                if (wx2Var == null) {
                    if (b(context)) {
                        wx2Var = new vx2(context, new sa2(12451000, 12451000));
                        zza = wx2Var;
                    } else {
                        wx2Var = new wx2((byte) 0);
                        zza = wx2Var;
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return wx2Var;
    }

    public static boolean b(Context context) {
        Boolean boolValueOf;
        if (context != null) {
            synchronized (g) {
                try {
                    boolValueOf = h;
                    if (boolValueOf == null) {
                        boolValueOf = Boolean.valueOf(is2.e.d.nextInt(100) < ((Integer) rs2.d.c.a(ns2.zzmD)).intValue());
                        h = boolValueOf;
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
            if (boolValueOf.booleanValue()) {
                if (!((Boolean) rs2.d.c.a(ns2.zzhC)).booleanValue()) {
                    return true;
                }
            }
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:23:0x0075  */
    /* JADX WARN: Code duplicated, block: B:76:0x01a9  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:76:0x01a9 -> B:142:0x01aa). Please report as a decompilation issue!!! */
    @Override // defpackage.xx2
    public final void d(Throwable th, String str, float f) {
        Throwable th2;
        int i;
        String str2;
        boolean zIsInstantApp;
        String packageName;
        PackageInfo packageInfoB;
        ActivityManager activityManager;
        ActivityManager.MemoryInfo memoryInfo;
        Context context = this.a;
        Handler handler = ea3.zza;
        int i2 = 1;
        if (((Boolean) bt2.zze.b()).booleanValue()) {
            th2 = th;
        } else {
            LinkedList linkedList = new LinkedList();
            for (Throwable cause = th; cause != null; cause = cause.getCause()) {
                linkedList.push(cause);
            }
            th2 = null;
            while (!linkedList.isEmpty()) {
                Throwable th3 = (Throwable) linkedList.pop();
                StackTraceElement[] stackTrace = th3.getStackTrace();
                if (((Boolean) rs2.d.c.a(ns2.zzcs)).booleanValue() && stackTrace != null && stackTrace.length == 0) {
                    String name = th3.getClass().getName();
                    if (TextUtils.isEmpty(name) ? false : name.startsWith((String) bt2.zzd.b())) {
                        i = i2;
                    } else {
                        i = 0;
                    }
                } else {
                    i = 0;
                }
                ArrayList arrayList = new ArrayList();
                arrayList.add(new StackTraceElement(th3.getClass().getName(), "<filtered>", "<filtered>", i2));
                for (StackTraceElement stackTraceElement : stackTrace) {
                    String className = stackTraceElement.getClassName();
                    if (TextUtils.isEmpty(className) ? false : className.startsWith((String) bt2.zzd.b())) {
                        arrayList.add(stackTraceElement);
                        i = 1;
                    } else {
                        String className2 = stackTraceElement.getClassName();
                        if (!TextUtils.isEmpty(className2) && (className2.startsWith("android.") || className2.startsWith("java."))) {
                            arrayList.add(stackTraceElement);
                        } else {
                            arrayList.add(new StackTraceElement("<filtered>", "<filtered>", "<filtered>", 1));
                        }
                    }
                }
                if (i != 0) {
                    th2 = th2 == null ? new Throwable(th3.getMessage()) : new Throwable(th3.getMessage(), th2);
                    th2.setStackTrace((StackTraceElement[]) arrayList.toArray(new StackTraceElement[0]));
                }
                i2 = 1;
            }
        }
        if (th2 != null) {
            String name2 = th.getClass().getName();
            StringWriter stringWriter = new StringWriter();
            th.printStackTrace(new PrintWriter(stringWriter));
            String string = stringWriter.toString();
            if (((Boolean) rs2.d.c.a(ns2.zziL)).booleanValue()) {
                StringWriter stringWriter2 = new StringWriter();
                th.printStackTrace(new PrintWriter(stringWriter2));
                String strA = ea3.a(stringWriter2.toString(), "SHA-256");
                if (strA == null) {
                    strA = "";
                }
                str2 = strA;
            } else {
                str2 = "";
            }
            double d = f;
            double dRandom = Math.random();
            int i3 = f > qf.HUE_RED ? (int) (1.0f / f) : 1;
            if (dRandom < d) {
                ArrayList arrayList2 = new ArrayList();
                try {
                    x91 x91VarA = hi2.a(context);
                    if (Binder.getCallingUid() == Process.myUid()) {
                        zIsInstantApp = pl0.x(x91VarA.zza);
                    } else if (uy1.e()) {
                        Context context2 = x91VarA.zza;
                        String nameForUid = context2.getPackageManager().getNameForUid(Binder.getCallingUid());
                        if (nameForUid != null) {
                            zIsInstantApp = context2.getPackageManager().isInstantApp(nameForUid);
                        } else {
                            zIsInstantApp = false;
                        }
                    } else {
                        zIsInstantApp = false;
                    }
                } catch (Throwable th4) {
                    li3.d("Error fetching instant app info", th4);
                }
                try {
                    packageName = context.getPackageName();
                } catch (Throwable unused) {
                    li3.e("Cannot obtain package name, proceeding.");
                    packageName = "unknown";
                }
                Uri.Builder builderAppendQueryParameter = new Uri.Builder().scheme("https").path("//pagead2.googlesyndication.com/pagead/gen_204").appendQueryParameter("is_aia", Boolean.toString(zIsInstantApp)).appendQueryParameter("id", "gmob-apps-report-exception").appendQueryParameter("os", Build.VERSION.RELEASE).appendQueryParameter("api", String.valueOf(Build.VERSION.SDK_INT));
                String str3 = Build.MANUFACTURER;
                String str4 = Build.MODEL;
                if (!str4.startsWith(str3)) {
                    str4 = str3 + " " + str4;
                }
                Uri.Builder builderAppendQueryParameter2 = builderAppendQueryParameter.appendQueryParameter("device", str4);
                sa2 sa2Var = this.c;
                Uri.Builder builderAppendQueryParameter3 = builderAppendQueryParameter2.appendQueryParameter("js", sa2Var.afmaVersion).appendQueryParameter("appid", packageName).appendQueryParameter("exceptiontype", name2).appendQueryParameter("stacktrace", string);
                g9 g9Var = rs2.d.a;
                ArrayList arrayList3 = new ArrayList();
                ArrayList arrayList4 = (ArrayList) g9Var.c;
                int size = arrayList4.size();
                int i4 = 0;
                while (i4 < size) {
                    Object obj = arrayList4.get(i4);
                    i4++;
                    String str5 = (String) rs2.d.c.a((js2) obj);
                    if (!TextUtils.isEmpty(str5)) {
                        arrayList3.add(str5);
                    }
                }
                ArrayList arrayList5 = new ArrayList();
                y23.u(arrayList5, new qs2("", "gad:dynamite_module:experiment_id", 4));
                y23.u(arrayList5, ws2.zza);
                y23.u(arrayList5, ws2.zzb);
                y23.u(arrayList5, ws2.zzc);
                y23.u(arrayList5, ws2.zzd);
                y23.u(arrayList5, ws2.zze);
                y23.u(arrayList5, ws2.zzu);
                y23.u(arrayList5, ws2.zzf);
                y23.u(arrayList5, ws2.zzm);
                y23.u(arrayList5, ws2.zzn);
                y23.u(arrayList5, ws2.zzo);
                y23.u(arrayList5, ws2.zzp);
                y23.u(arrayList5, ws2.zzq);
                y23.u(arrayList5, ws2.zzr);
                y23.u(arrayList5, ws2.zzs);
                y23.u(arrayList5, ws2.zzt);
                y23.u(arrayList5, ws2.zzg);
                y23.u(arrayList5, ws2.zzh);
                y23.u(arrayList5, ws2.zzi);
                y23.u(arrayList5, ws2.zzj);
                y23.u(arrayList5, ws2.zzk);
                y23.u(arrayList5, ws2.zzl);
                arrayList3.addAll(arrayList5);
                Uri.Builder builderAppendQueryParameter4 = builderAppendQueryParameter3.appendQueryParameter("eids", TextUtils.join(",", arrayList3)).appendQueryParameter("exceptionkey", str).appendQueryParameter("cl", "726272644").appendQueryParameter("rc", "dev").appendQueryParameter("sampling_rate", Integer.toString(i3)).appendQueryParameter("pb_tm", String.valueOf(bt2.zzc.b())).appendQueryParameter("gmscv", String.valueOf(GoogleApiAvailabilityLight.getInstance().getApkVersion(context))).appendQueryParameter("lite", true != sa2Var.isLiteSdk ? "0" : "1");
                if (!TextUtils.isEmpty(str2)) {
                    builderAppendQueryParameter4.appendQueryParameter("hash", str2);
                }
                if (((Boolean) rs2.d.c.a(ns2.zzhI)).booleanValue()) {
                    if (context == null || (activityManager = (ActivityManager) context.getSystemService("activity")) == null) {
                        memoryInfo = null;
                    } else {
                        memoryInfo = new ActivityManager.MemoryInfo();
                        try {
                            activityManager.getMemoryInfo(memoryInfo);
                        } catch (NullPointerException unused2) {
                            li3.e("Error retrieving the memory information.");
                        }
                    }
                    if (memoryInfo != null) {
                        builderAppendQueryParameter4.appendQueryParameter("available_memory", Long.toString(memoryInfo.availMem));
                        builderAppendQueryParameter4.appendQueryParameter("total_memory", Long.toString(memoryInfo.totalMem));
                        builderAppendQueryParameter4.appendQueryParameter("is_low_memory", true != memoryInfo.lowMemory ? "0" : "1");
                    }
                }
                if (((Boolean) rs2.d.c.a(ns2.zzhH)).booleanValue()) {
                    String str6 = this.e;
                    if (!TextUtils.isEmpty(str6)) {
                        builderAppendQueryParameter4.appendQueryParameter("countrycode", str6);
                    }
                    String str7 = this.f;
                    if (!TextUtils.isEmpty(str7)) {
                        builderAppendQueryParameter4.appendQueryParameter("psv", str7);
                    }
                    if (Build.VERSION.SDK_INT >= 26) {
                        packageInfoB = WebView.getCurrentWebViewPackage();
                    } else if (context == null) {
                        packageInfoB = null;
                    } else {
                        try {
                            packageInfoB = hi2.a(context).b(128, "com.android.webview");
                        } catch (PackageManager.NameNotFoundException unused3) {
                            packageInfoB = null;
                        }
                    }
                    if (packageInfoB != null) {
                        builderAppendQueryParameter4.appendQueryParameter("wvvc", Integer.toString(packageInfoB.versionCode));
                        builderAppendQueryParameter4.appendQueryParameter("wvvn", packageInfoB.versionName);
                        builderAppendQueryParameter4.appendQueryParameter("wvpn", packageInfoB.packageName);
                    }
                }
                PackageInfo packageInfo = this.d;
                if (packageInfo != null) {
                    builderAppendQueryParameter4.appendQueryParameter("appvc", String.valueOf(packageInfo.versionCode));
                    builderAppendQueryParameter4.appendQueryParameter("appvn", packageInfo.versionName);
                }
                arrayList2.add(builderAppendQueryParameter4.toString());
                int size2 = arrayList2.size();
                int i5 = 0;
                while (i5 < size2) {
                    Object obj2 = arrayList2.get(i5);
                    i5++;
                    final String str8 = (String) obj2;
                    final am3 am3Var = new am3();
                    this.b.execute(new Runnable() { // from class: qx2
                        @Override // java.lang.Runnable
                        public final void run() {
                            am3Var.a(str8);
                        }
                    });
                }
            }
        }
    }

    @Override // defpackage.xx2
    public final void e(String str, Exception exc) {
        d(exc, str, 1.0f);
    }
}
