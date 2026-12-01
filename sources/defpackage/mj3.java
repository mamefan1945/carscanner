package defpackage;

import android.content.Context;
import android.content.ServiceConnection;
import android.os.HandlerThread;
import android.os.Looper;
import com.google.android.gms.common.ConnectionResult;
import java.util.HashMap;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mj3 {
    public static final Object g = new Object();
    public static mj3 h;
    public static HandlerThread i;
    public final HashMap a = new HashMap();
    public final Context b;
    public volatile yk2 c;
    public final br d;
    public final short e;
    public final int f;

    public mj3(Context context, Looper looper) {
        hg0 hg0Var = new hg0(this, (byte) 2);
        this.b = context.getApplicationContext();
        yk2 yk2Var = new yk2(looper, hg0Var);
        Looper.getMainLooper();
        this.c = yk2Var;
        if (br.b == null) {
            synchronized (br.a) {
                try {
                    if (br.b == null) {
                        br.b = new br();
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        br brVar = br.b;
        e03.g(brVar);
        this.d = brVar;
        this.e = (short) 5000;
        this.f = 300000;
    }

    public static HandlerThread a() {
        synchronized (g) {
            try {
                HandlerThread handlerThread = i;
                if (handlerThread != null) {
                    return handlerThread;
                }
                HandlerThread handlerThread2 = new HandlerThread("GoogleApiHandler", 9);
                i = handlerThread2;
                handlerThread2.start();
                return i;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final ConnectionResult b(xh3 xh3Var, k73 k73Var, String str, Executor executor) {
        HashMap map = this.a;
        synchronized (map) {
            try {
                ni3 ni3Var = (ni3) map.get(xh3Var);
                ConnectionResult connectionResultA = null;
                if (executor == null) {
                    executor = null;
                }
                if (ni3Var == null) {
                    ni3Var = new ni3(this, xh3Var);
                    ni3Var.a.put(k73Var, k73Var);
                    connectionResultA = ni3Var.a(str, executor);
                    map.put(xh3Var, ni3Var);
                } else {
                    this.c.removeMessages(0, xh3Var);
                    if (ni3Var.a.containsKey(k73Var)) {
                        String string = xh3Var.toString();
                        StringBuilder sb = new StringBuilder(string.length() + 81);
                        sb.append("Trying to bind a GmsServiceConnection that was already connected before.  config=");
                        sb.append(string);
                        throw new IllegalStateException(sb.toString());
                    }
                    ni3Var.a.put(k73Var, k73Var);
                    byte b = ni3Var.b;
                    if (b == 1) {
                        k73Var.onServiceConnected(ni3Var.f, ni3Var.d);
                    } else if (b == 2) {
                        connectionResultA = ni3Var.a(str, executor);
                    }
                }
                if (ni3Var.c) {
                    return ConnectionResult.RESULT_SUCCESS;
                }
                if (connectionResultA == null) {
                    connectionResultA = new ConnectionResult(-1);
                }
                return connectionResultA;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void c(String str, ServiceConnection serviceConnection, boolean z) {
        xh3 xh3Var = new xh3(str, z);
        e03.h(serviceConnection, "ServiceConnection must not be null");
        HashMap map = this.a;
        synchronized (map) {
            try {
                ni3 ni3Var = (ni3) map.get(xh3Var);
                if (ni3Var == null) {
                    String string = xh3Var.toString();
                    StringBuilder sb = new StringBuilder(string.length() + 50);
                    sb.append("Nonexistent connection status for service config: ");
                    sb.append(string);
                    throw new IllegalStateException(sb.toString());
                }
                if (!ni3Var.a.containsKey(serviceConnection)) {
                    String string2 = xh3Var.toString();
                    StringBuilder sb2 = new StringBuilder(string2.length() + 76);
                    sb2.append("Trying to unbind a GmsServiceConnection  that was not bound before.  config=");
                    sb2.append(string2);
                    throw new IllegalStateException(sb2.toString());
                }
                ni3Var.a.remove(serviceConnection);
                if (ni3Var.a.isEmpty()) {
                    this.c.sendMessageDelayed(this.c.obtainMessage(0, xh3Var), this.e);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
