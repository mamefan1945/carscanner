package defpackage;

import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.ServiceConnection;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.IBinder;
import android.os.StrictMode;
import android.util.Log;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.android.gms.common.ConnectionResult;
import java.util.HashMap;
import java.util.Iterator;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ni3 implements ServiceConnection {
    public final HashMap a = new HashMap();
    public byte b = 2;
    public boolean c;
    public IBinder d;
    public final xh3 e;
    public ComponentName f;
    public final /* synthetic */ mj3 g;

    public ni3(mj3 mj3Var, xh3 xh3Var) {
        this.g = mj3Var;
        this.e = xh3Var;
    }

    /* JADX WARN: Code duplicated, block: B:24:0x0076 A[Catch: all -> 0x008b, TRY_LEAVE, TryCatch #2 {all -> 0x008b, blocks: (B:6:0x0027, B:16:0x005d, B:19:0x0065, B:22:0x0072, B:24:0x0076, B:30:0x008e, B:31:0x0090, B:32:0x0097, B:21:0x006b, B:9:0x003b, B:10:0x0044, B:13:0x0054), top: B:45:0x0027 }] */
    /* JADX WARN: Code duplicated, block: B:29:0x008d  */
    public final ConnectionResult a(String str, Executor executor) {
        boolean zBindService;
        try {
            Intent intentA = hn2.a(this.g.b, this.e);
            this.b = (byte) 3;
            StrictMode.VmPolicy vmPolicy = StrictMode.getVmPolicy();
            if (Build.VERSION.SDK_INT >= 31) {
                StrictMode.setVmPolicy(xz2.a(new StrictMode.VmPolicy.Builder(vmPolicy)).build());
            }
            try {
                mj3 mj3Var = this.g;
                br brVar = mj3Var.d;
                Context context = mj3Var.b;
                xh3 xh3Var = this.e;
                brVar.getClass();
                ComponentName component = intentA.getComponent();
                if (component != null) {
                    String packageName = component.getPackageName();
                    "com.google.android.gms".equals(packageName);
                    try {
                        zBindService = false;
                        if ((hi2.a(context).a(0, packageName).flags & AccessibilityNodeInfoCompat.ACTION_SET_TEXT) != 0) {
                            Log.w("ConnectionTracker", "Attempted to bind to a service in a STOPPED package.");
                        }
                    } catch (PackageManager.NameNotFoundException unused) {
                    }
                    this.c = zBindService;
                    if (zBindService) {
                        mj3Var.c.sendMessageDelayed(mj3Var.c.obtainMessage(1, xh3Var), mj3Var.f);
                        return ConnectionResult.RESULT_SUCCESS;
                    }
                    this.b = (byte) 2;
                    try {
                        mj3Var.d.a(mj3Var.b, this);
                    } catch (IllegalArgumentException unused2) {
                    }
                    return new ConnectionResult(16);
                }
                if (executor == null) {
                    executor = null;
                }
                zBindService = (Build.VERSION.SDK_INT < 29 || executor == null) ? context.bindService(intentA, this, 4225) : context.bindService(intentA, 4225, executor, this);
                this.c = zBindService;
                if (zBindService) {
                    mj3Var.c.sendMessageDelayed(mj3Var.c.obtainMessage(1, xh3Var), mj3Var.f);
                    return ConnectionResult.RESULT_SUCCESS;
                }
                this.b = (byte) 2;
                mj3Var.d.a(mj3Var.b, this);
                return new ConnectionResult(16);
            } finally {
                StrictMode.setVmPolicy(vmPolicy);
            }
        } catch (um2 e) {
            return e.zza;
        }
    }

    @Override // android.content.ServiceConnection
    public final void onBindingDied(ComponentName componentName) {
        onServiceDisconnected(componentName);
    }

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        mj3 mj3Var = this.g;
        synchronized (mj3Var.a) {
            try {
                mj3Var.c.removeMessages(1, this.e);
                this.d = iBinder;
                this.f = componentName;
                Iterator it = this.a.values().iterator();
                while (it.hasNext()) {
                    ((ServiceConnection) it.next()).onServiceConnected(componentName, iBinder);
                }
                this.b = (byte) 1;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // android.content.ServiceConnection
    public final void onServiceDisconnected(ComponentName componentName) {
        mj3 mj3Var = this.g;
        synchronized (mj3Var.a) {
            try {
                mj3Var.c.removeMessages(1, this.e);
                this.d = null;
                this.f = componentName;
                Iterator it = this.a.values().iterator();
                while (it.hasNext()) {
                    ((ServiceConnection) it.next()).onServiceDisconnected(componentName);
                }
                this.b = (byte) 2;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
