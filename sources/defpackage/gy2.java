package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.datatransport.Transformer;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.tasks.Continuation;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gy2 implements Continuation, xt2, x23, d20, RemoteCall, Transformer, b20, gc3, lj3 {
    public static final /* synthetic */ gy2 b = new gy2(0);
    public static final /* synthetic */ gy2 c = new gy2(1);
    public static final /* synthetic */ gy2 d = new gy2(2);
    public static final /* synthetic */ gy2 e = new gy2(5);
    public static final /* synthetic */ gy2 f = new gy2(6);
    public static final /* synthetic */ gy2 g = new gy2(8);
    public final /* synthetic */ byte a;

    public /* synthetic */ gy2(byte b2) {
        this.a = b2;
    }

    public static final cc3 h(Object obj, Object obj2) {
        cc3 cc3Var = (cc3) obj;
        cc3 cc3Var2 = (cc3) obj2;
        if (!cc3Var2.isEmpty()) {
            if (!cc3Var.a) {
                if (cc3Var.isEmpty()) {
                    cc3Var = new cc3();
                } else {
                    cc3 cc3Var3 = new cc3(cc3Var);
                    cc3Var3.a = true;
                    cc3Var = cc3Var3;
                }
            }
            cc3Var.b();
            if (!cc3Var2.isEmpty()) {
                cc3Var.putAll(cc3Var2);
            }
        }
        return cc3Var;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public /* synthetic */ Object mo70a() {
        return new ml2();
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        switch (this.a) {
            case 5:
                ((e73) obj).A((TaskCompletionSource) obj2);
                break;
            default:
                dm3 dm3Var = (dm3) ((e73) obj).d();
                y43 y43Var = new y43((TaskCompletionSource) obj2, (byte) 3);
                Parcel parcelI1 = dm3Var.i1();
                int i = pz2.zza;
                parcelI1.writeStrongBinder(y43Var);
                dm3Var.l1(parcelI1, 95);
                break;
        }
    }

    @Override // defpackage.gc3
    public qc3 b(Class cls) {
        throw new IllegalStateException("This should never be called.");
    }

    @Override // defpackage.gc3
    public boolean c(Class cls) {
        return false;
    }

    @Override // defpackage.b20
    public int d(Context context, String str, boolean z) {
        return e20.d(context, str, z);
    }

    @Override // defpackage.b20
    public int e(Context context, String str) {
        return e20.a(context, str);
    }

    @Override // defpackage.xt2
    public /* synthetic */ void f(e73 e73Var, ListenerHolder.ListenerKey listenerKey, boolean z, TaskCompletionSource taskCompletionSource) {
        switch (this.a) {
            case 2:
                e73Var.y(listenerKey, z, taskCompletionSource);
                break;
            default:
                e73Var.x(listenerKey, z, taskCompletionSource);
                break;
        }
    }

    @Override // defpackage.d20
    public c20 g(Context context, String str, b20 b20Var) {
        int i = -1;
        int i2 = 0;
        switch (this.a) {
            case 4:
                c20 c20Var = new c20();
                int iE = b20Var.e(context, str);
                c20Var.localVersion = iE;
                c20Var.selection = iE == 0 ? 0 : -1;
                return c20Var;
            case 13:
                c20 c20Var2 = new c20();
                int iE2 = b20Var.e(context, str);
                c20Var2.localVersion = iE2;
                if (iE2 != 0) {
                    c20Var2.selection = -1;
                } else {
                    int iD = b20Var.d(context, str, true);
                    c20Var2.remoteVersion = iD;
                    if (iD != 0) {
                        c20Var2.selection = 1;
                    }
                }
                return c20Var2;
            case 14:
                c20 c20Var3 = new c20();
                int iD2 = b20Var.d(context, str, false);
                c20Var3.remoteVersion = iD2;
                c20Var3.selection = iD2 == 0 ? 0 : 1;
                return c20Var3;
            default:
                c20 c20Var4 = new c20();
                c20Var4.localVersion = b20Var.e(context, str);
                int iD3 = b20Var.d(context, str, true);
                c20Var4.remoteVersion = iD3;
                int i3 = c20Var4.localVersion;
                if (i3 == 0) {
                    if (iD3 == 0) {
                        i = 0;
                    }
                    c20Var4.selection = i;
                    return c20Var4;
                }
                i2 = i3;
                if (iD3 >= i2) {
                    i = 1;
                }
                c20Var4.selection = i;
                return c20Var4;
        }
    }

    @Override // com.google.android.gms.tasks.Continuation
    public /* synthetic */ Object then(Task task) {
        switch (this.a) {
            case 0:
                Api.ClientKey clientKey = mu2.k;
                break;
            default:
                Api.ClientKey clientKey2 = mu2.k;
                break;
        }
        return null;
    }

    @Override // defpackage.lj3
    public Object zza(IBinder iBinder) {
        IBinder iBinder2 = iBinder;
        if (iBinder2 == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManagerCreator");
        return iInterfaceQueryLocalInterface instanceof jz2 ? (jz2) iInterfaceQueryLocalInterface : new jz2(iBinder2);
    }
}
