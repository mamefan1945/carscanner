package defpackage;

import android.content.ComponentName;
import android.os.Handler;
import android.os.Message;
import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hg0 implements Handler.Callback {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ hg0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    private final boolean a(Message message) {
        if (message.what != 0) {
            return false;
        }
        aw awVar = (aw) this.b;
        if (message.obj != null) {
            ui2.a();
            return false;
        }
        synchronized (awVar.a) {
            throw null;
        }
    }

    @Override // android.os.Handler.Callback
    public final boolean handleMessage(Message message) {
        switch (this.a) {
            case 0:
                ig0 ig0Var = (ig0) this.b;
                int i = message.what;
                if (i == 1) {
                    ig0Var.b((fg0) message.obj);
                    return true;
                }
                if (i == 2) {
                    ig0Var.d.clear((fg0) message.obj);
                }
                return false;
            case 1:
                return a(message);
            default:
                int i2 = message.what;
                if (i2 == 0) {
                    mj3 mj3Var = (mj3) this.b;
                    synchronized (mj3Var.a) {
                        try {
                            xh3 xh3Var = (xh3) message.obj;
                            ni3 ni3Var = (ni3) mj3Var.a.get(xh3Var);
                            if (ni3Var != null && ni3Var.a.isEmpty()) {
                                if (ni3Var.c) {
                                    xh3 xh3Var2 = ni3Var.e;
                                    mj3 mj3Var2 = ni3Var.g;
                                    mj3Var2.c.removeMessages(1, xh3Var2);
                                    mj3Var2.d.a(mj3Var2.b, ni3Var);
                                    ni3Var.c = false;
                                    ni3Var.b = (byte) 2;
                                }
                                mj3Var.a.remove(xh3Var);
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                        break;
                    }
                    return true;
                }
                if (i2 != 1) {
                    return false;
                }
                mj3 mj3Var3 = (mj3) this.b;
                synchronized (mj3Var3.a) {
                    try {
                        xh3 xh3Var3 = (xh3) message.obj;
                        ni3 ni3Var2 = (ni3) mj3Var3.a.get(xh3Var3);
                        if (ni3Var2 != null && ni3Var2.b == 3) {
                            String strValueOf = String.valueOf(xh3Var3);
                            StringBuilder sb = new StringBuilder(strValueOf.length() + 47);
                            sb.append("Timeout waiting for ServiceConnection callback ");
                            sb.append(strValueOf);
                            Log.e("GmsClientSupervisor", sb.toString(), new Exception());
                            ComponentName componentName = ni3Var2.f;
                            if (componentName == null) {
                                xh3Var3.getClass();
                                componentName = null;
                            }
                            if (componentName == null) {
                                xh3Var3.getClass();
                                componentName = new ComponentName("com.google.android.gms", "unknown");
                            }
                            ni3Var2.onServiceDisconnected(componentName);
                        }
                    } catch (Throwable th2) {
                        throw th2;
                    }
                    break;
                }
                return true;
        }
    }
}
