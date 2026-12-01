package defpackage;

import android.app.Application;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Bundle;
import android.preference.PreferenceManager;
import android.text.TextUtils;
import android.util.Log;
import android.webkit.WebSettings;
import java.io.IOException;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URI;
import java.net.URISyntaxException;
import java.util.ArrayDeque;
import java.util.Collection;
import java.util.Queue;
import java.util.Scanner;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicReference;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v23 {
    public final Application b;
    public final f23 c;
    public final Executor d;
    public final boolean e;
    public final AtomicReference f = new AtomicReference(new ArrayDeque());
    public final AtomicReference zzb = new AtomicReference(new ArrayDeque());
    public final AtomicReference g = new AtomicReference(new ArrayDeque());
    public final AtomicReference h = new AtomicReference(new ArrayDeque());
    public final AtomicReference i = new AtomicReference(new ArrayDeque());
    public final AtomicReference j = new AtomicReference(new ArrayDeque());
    public final AtomicReference zzc = new AtomicReference(new ArrayDeque());
    public final AtomicReference a = new AtomicReference(null);

    public v23(Application application, Executor executor, f23 f23Var, boolean z) {
        this.e = z;
        this.b = application;
        this.c = f23Var;
        this.d = executor;
    }

    public final void a(Queue queue, int i, int i2, String str) {
        Bundle bundle;
        Long l = (Long) queue.poll();
        if (l != null) {
            long jCurrentTimeMillis = System.currentTimeMillis() - l.longValue();
            if (str != null) {
                i = i2;
            }
            AtomicReference atomicReference = this.j;
            Queue queue2 = (Queue) atomicReference.get();
            f23 f23Var = this.c;
            Application application = f23Var.a;
            je3 je3VarM = me3.m();
            uc3 uc3VarM = hd3.m();
            yc3 yc3VarM = zc3.m();
            yc3VarM.b();
            zc3.p((zc3) yc3VarM.zza, i);
            if (str != null) {
                yc3VarM.b();
                zc3.n((zc3) yc3VarM.zza, str);
            }
            if (jCurrentTimeMillis > 0) {
                yc3VarM.b();
                zc3.o((zc3) yc3VarM.zza, jCurrentTimeMillis);
            }
            zc3 zc3Var = (zc3) yc3VarM.a();
            uc3VarM.b();
            hd3.r((hd3) uc3VarM.zza, zc3Var);
            String str2 = f23Var.e;
            PackageInfo packageInfo = null;
            if (str2 == null) {
                try {
                    bundle = application.getPackageManager().getApplicationInfo(application.getPackageName(), 128).metaData;
                } catch (PackageManager.NameNotFoundException unused) {
                    bundle = null;
                }
                if (bundle != null) {
                    f23Var.e = bundle.getString("com.google.android.gms.ads.APPLICATION_ID");
                }
                if (TextUtils.isEmpty(f23Var.e)) {
                    Log.w("UserMessagingPlatform", "The UMP SDK requires a valid application ID in your AndroidManifest.xml through a com.google.android.gms.ads.APPLICATION_ID meta-data tag.\nExample AndroidManifest:\n    <meta-data\n        android:name=\"com.google.android.gms.ads.APPLICATION_ID\"\n        android:value=\"ca-app-pub-0000000000000000~0000000000\">");
                }
                str2 = f23Var.e;
            }
            if (str2 != null) {
                uc3VarM.b();
                hd3.o((hd3) uc3VarM.zza, str2);
            }
            gd3 gd3Var = f23Var.b;
            if (gd3Var == null) {
                ad3 ad3VarM = gd3.m();
                ad3VarM.b();
                gd3.n((gd3) ad3VarM.zza);
                gd3Var = (gd3) ad3VarM.a();
                f23Var.b = gd3Var;
            }
            uc3VarM.b();
            hd3.s((hd3) uc3VarM.zza, gd3Var);
            xc3 xc3Var = f23Var.d;
            if (xc3Var == null) {
                wc3 wc3VarM = xc3.m();
                int i3 = Build.VERSION.SDK_INT;
                wc3VarM.b();
                xc3.n((xc3) wc3VarM.zza, i3);
                String str3 = Build.MODEL;
                wc3VarM.b();
                xc3.o((xc3) wc3VarM.zza);
                wc3VarM.b();
                xc3.q((xc3) wc3VarM.zza);
                String str4 = Build.VERSION.RELEASE;
                wc3VarM.b();
                xc3.p((xc3) wc3VarM.zza);
                xc3Var = (xc3) wc3VarM.a();
                f23Var.d = xc3Var;
            }
            uc3VarM.b();
            hd3.q((hd3) uc3VarM.zza, xc3Var);
            tc3 tc3Var = f23Var.c;
            byte b = 0;
            if (tc3Var == null) {
                String packageName = application.getPackageName();
                try {
                    packageInfo = application.getPackageManager().getPackageInfo(packageName, 0);
                } catch (PackageManager.NameNotFoundException unused2) {
                }
                if (packageInfo != null) {
                    rc3 rc3VarM = tc3.m();
                    String string = Long.toString(Build.VERSION.SDK_INT >= 28 ? packageInfo.getLongVersionCode() : packageInfo.versionCode);
                    rc3VarM.b();
                    tc3.o((tc3) rc3VarM.zza, string);
                    rc3VarM.b();
                    tc3.n((tc3) rc3VarM.zza, packageName);
                    f23Var.c = (tc3) rc3VarM.a();
                }
                tc3Var = f23Var.c;
            }
            if (tc3Var != null) {
                uc3VarM.b();
                hd3.p((hd3) uc3VarM.zza, tc3Var);
            }
            String string2 = PreferenceManager.getDefaultSharedPreferences(application).getString("UMP_eids", "");
            if (string2 != null && !string2.isEmpty()) {
                o53 o53Var = new o53(string2, b);
                while (o53Var.hasNext()) {
                    String str5 = (String) o53Var.next();
                    uc3VarM.b();
                    hd3.n((hd3) uc3VarM.zza, str5);
                }
            }
            hd3 hd3Var = (hd3) uc3VarM.a();
            je3VarM.b();
            me3.n((me3) je3VarM.zza, hd3Var);
            long jCurrentTimeMillis2 = System.currentTimeMillis();
            je3VarM.b();
            me3.o((me3) je3VarM.zza, jCurrentTimeMillis2);
            queue2.add((me3) je3VarM.a());
            if (this.e) {
                ((ArrayDeque) this.zzc.get()).addAll((Collection) atomicReference.get());
            }
            this.d.execute(new Runnable() { // from class: n23
                @Override // java.lang.Runnable
                public final void run() {
                    v23 v23Var = this.zza;
                    AtomicReference atomicReference2 = v23Var.j;
                    String str6 = (String) v23Var.a.get();
                    if (str6 == null) {
                        Log.w("UserMessagingPlatform", "Metrics reporting URL is not set yet.");
                        return;
                    }
                    int size = ((Queue) atomicReference2.get()).size();
                    for (int i4 = 0; i4 < size; i4++) {
                        me3 me3Var = (me3) ((Queue) atomicReference2.get()).poll();
                        if (me3Var != null) {
                            try {
                                HttpURLConnection httpURLConnection = (HttpURLConnection) new URI(str6).toURL().openConnection();
                                httpURLConnection.setRequestProperty("User-Agent", WebSettings.getDefaultUserAgent(v23Var.b));
                                httpURLConnection.setConnectTimeout(10000);
                                httpURLConnection.setReadTimeout(30000);
                                httpURLConnection.setDoOutput(true);
                                httpURLConnection.setRequestMethod("POST");
                                httpURLConnection.setRequestProperty("Content-Type", "application/protobuf");
                                OutputStream outputStream = httpURLConnection.getOutputStream();
                                int iC = me3Var.c();
                                Logger logger = jj3.b;
                                if (iC > 4096) {
                                    iC = 4096;
                                }
                                ij3 ij3Var = new ij3(outputStream, iC);
                                me3Var.a(ij3Var);
                                if (ij3Var.f > 0) {
                                    ij3Var.d();
                                }
                                int responseCode = httpURLConnection.getResponseCode();
                                if (responseCode != 200 && responseCode != 204) {
                                    Log.w("UserMessagingPlatform", "Fail to ping metrics reporting URL: Http error code - " + responseCode + ".\n" + (httpURLConnection.getErrorStream() != null ? new Scanner(httpURLConnection.getErrorStream()).useDelimiter("\\A").next() : null));
                                    ((Queue) atomicReference2.get()).add(me3Var);
                                }
                            } catch (IOException e) {
                                Log.w("UserMessagingPlatform", "Fail to ping metrics reporting URL: ".concat(String.valueOf(e.getMessage())));
                                ((Queue) atomicReference2.get()).add(me3Var);
                            } catch (URISyntaxException e2) {
                                Log.w("UserMessagingPlatform", "Metrics reporting URL " + str6 + " is not valid: " + e2.getMessage());
                            }
                        }
                    }
                }
            });
        }
    }
}
