package defpackage;

import android.app.Application;
import android.content.Context;
import android.content.res.Resources;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.util.ArrayList;
import java.util.Random;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class la3 {
    public static volatile la3 f;
    public final AppMeasurementSdk a;
    public int b;
    public boolean c;
    public final String d;
    public volatile t23 e;
    protected final wn zza = jg0.a;
    protected final ExecutorService zzb;

    public la3(Context context, Bundle bundle) {
        String string;
        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(1, 1, 60L, TimeUnit.SECONDS, new LinkedBlockingQueue(), new qx(this));
        threadPoolExecutor.allowCoreThreadTimeOut(true);
        this.zzb = Executors.unconfigurableExecutorService(threadPoolExecutor);
        this.a = new AppMeasurementSdk(this);
        new ArrayList();
        byte b = 0;
        try {
            String strV = px2.v(context);
            Resources resources = context.getResources();
            int identifier = resources.getIdentifier("google_app_id", TypedValues.Custom.S_STRING, TextUtils.isEmpty(strV) ? px2.v(context) : strV);
            if (identifier == 0) {
                string = null;
            } else {
                try {
                    string = resources.getString(identifier);
                } catch (Resources.NotFoundException unused) {
                    string = null;
                }
            }
            if (string != null) {
                try {
                    Class.forName("com.google.firebase.analytics.FirebaseAnalytics", false, la3.class.getClassLoader());
                } catch (ClassNotFoundException unused2) {
                    this.d = null;
                    this.c = true;
                    Log.w("FA", "Disabling data collection. Found google_app_id in strings.xml but Google Analytics for Firebase is missing. Add Google Analytics for Firebase to resume data collection.");
                    return;
                }
            }
        } catch (IllegalStateException unused3) {
        }
        this.d = "fa";
        a(new v53(this, context, bundle, b));
        Application application = (Application) context.getApplicationContext();
        if (application == null) {
            Log.w("FA", "Unable to register lifecycle notifications. Application null.");
        } else {
            application.registerActivityLifecycleCallbacks(new ha3(this));
        }
    }

    public static la3 c(Context context, Bundle bundle) {
        e03.g(context);
        if (f == null) {
            synchronized (la3.class) {
                try {
                    if (f == null) {
                        f = new la3(context, bundle);
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        return f;
    }

    public final void a(h93 h93Var) {
        this.zzb.execute(h93Var);
    }

    public final void b(Exception exc, boolean z, boolean z2) {
        this.c |= z;
        if (z) {
            Log.w("FA", "Data collection startup failed. No data will be collected.", exc);
            return;
        }
        if (z2) {
            a(new g53(this, exc));
        }
        Log.w("FA", "Error with data collection. Data lost.", exc);
    }

    public final long d() {
        h23 h23Var = new h23();
        a(new s63(this, h23Var));
        Long l = (Long) h23.m1(Long.class, h23Var.l1(500L));
        if (l != null) {
            return l.longValue();
        }
        wn wnVar = this.zza;
        long jNanoTime = System.nanoTime();
        ((jg0) wnVar).getClass();
        long jNextLong = new Random(jNanoTime ^ System.currentTimeMillis()).nextLong();
        int i = this.b + 1;
        this.b = i;
        return jNextLong + ((long) i);
    }
}
