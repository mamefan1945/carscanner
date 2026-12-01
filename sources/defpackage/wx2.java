package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.location.LastLocationRequest;
import com.google.android.gms.tasks.Continuation;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.concurrent.Executor;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wx2 implements xx2, lj3, RemoteCall, x23, iu, Continuation, yl3, d20, nk3 {
    public static final /* synthetic */ wx2 b = new wx2(2);
    public static final /* synthetic */ wx2 c = new wx2(5);
    public static final /* synthetic */ wx2 d = new wx2(6);
    public static final /* synthetic */ wx2 e = new wx2(7);
    public final /* synthetic */ byte a;

    public /* synthetic */ wx2(byte b2) {
        this.a = b2;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        switch (this.a) {
            case 3:
                return new bz2();
            case 8:
                return new j23();
            case 18:
                ExecutorService executorServiceNewSingleThreadExecutor = Executors.newSingleThreadExecutor(bi3.zza);
                vo.t(executorServiceNewSingleThreadExecutor);
                return executorServiceNewSingleThreadExecutor;
            default:
                ExecutorService executorServiceNewSingleThreadExecutor2 = Executors.newSingleThreadExecutor(ki3.zza);
                vo.t(executorServiceNewSingleThreadExecutor2);
                return executorServiceNewSingleThreadExecutor2;
        }
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        switch (this.a) {
            case 2:
                ((e73) obj).t(new LastLocationRequest(hu0.MAX_VALUE, 0, false, null), (TaskCompletionSource) obj2);
                break;
            case 5:
                dm3 dm3Var = (dm3) ((e73) obj).d();
                p43 p43Var = new p43(null, (TaskCompletionSource) obj2);
                Parcel parcelI1 = dm3Var.i1();
                int i = pz2.zza;
                parcelI1.writeStrongBinder(p43Var);
                dm3Var.l1(parcelI1, 67);
                break;
            default:
                ((e73) obj).B((TaskCompletionSource) obj2);
                break;
        }
    }

    @Override // defpackage.nk3
    /* JADX INFO: renamed from: b */
    public uk3 mo73b(Class cls) {
        throw new IllegalStateException("This should never be called.");
    }

    @Override // defpackage.nk3
    public boolean c(Class cls) {
        return false;
    }

    @Override // defpackage.d20
    public c20 g(Context context, String str, b20 b20Var) {
        int iD;
        int iD2;
        int i = 0;
        switch (this.a) {
            case 12:
                c20 c20Var = new c20();
                int iD3 = b20Var.d(context, str, true);
                c20Var.remoteVersion = iD3;
                if (iD3 != 0) {
                    c20Var.selection = 1;
                } else {
                    int iE = b20Var.e(context, str);
                    c20Var.localVersion = iE;
                    if (iE != 0) {
                        c20Var.selection = -1;
                    }
                }
                return c20Var;
            case 13:
            case 14:
            default:
                c20 c20Var2 = new c20();
                int iE2 = b20Var.e(context, str);
                c20Var2.localVersion = iE2;
                if (iE2 != 0) {
                    iD2 = b20Var.d(context, str, false);
                    c20Var2.remoteVersion = iD2;
                } else {
                    iD2 = b20Var.d(context, str, true);
                    c20Var2.remoteVersion = iD2;
                }
                int i2 = c20Var2.localVersion;
                if (i2 == 0) {
                    if (iD2 != 0) {
                    }
                    c20Var2.selection = i;
                    return c20Var2;
                }
                i = i2;
                i = iD2 >= i ? 1 : -1;
                c20Var2.selection = i;
                return c20Var2;
            case 15:
                c20 c20Var3 = new c20();
                c20Var3.localVersion = b20Var.e(context, str);
                int iD4 = b20Var.d(context, str, true);
                c20Var3.remoteVersion = iD4;
                int i3 = c20Var3.localVersion;
                if (i3 == 0) {
                    if (iD4 != 0) {
                    }
                    c20Var3.selection = i;
                    return c20Var3;
                }
                i = i3;
                i = i >= iD4 ? -1 : 1;
                c20Var3.selection = i;
                return c20Var3;
            case 16:
                c20 c20Var4 = new c20();
                int iE3 = b20Var.e(context, str);
                c20Var4.localVersion = iE3;
                if (iE3 != 0) {
                    iD = b20Var.d(context, str, false);
                    c20Var4.remoteVersion = iD;
                } else {
                    iD = b20Var.d(context, str, true);
                    c20Var4.remoteVersion = iD;
                }
                int i4 = c20Var4.localVersion;
                if (i4 == 0) {
                    if (iD != 0) {
                    }
                    c20Var4.selection = i;
                    return c20Var4;
                }
                i = i4;
                i = i >= iD ? -1 : 1;
                c20Var4.selection = i;
                return c20Var4;
        }
    }

    @Override // com.google.android.gms.tasks.Continuation
    public /* synthetic */ Object then(Task task) {
        return null;
    }

    @Override // defpackage.lj3
    public Object zza(IBinder iBinder) {
        IBinder iBinder2 = iBinder;
        if (iBinder2 == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdCreator");
        return iInterfaceQueryLocalInterface instanceof my2 ? (my2) iInterfaceQueryLocalInterface : new my2(iBinder2, "com.google.android.gms.ads.internal.rewarded.client.IRewardedAdCreator", (byte) 5);
    }

    @Override // defpackage.yl3
    public Object zzb() {
        Executor executor = w33.zzb;
        gw.v(executor);
        return new l73(executor);
    }

    @Override // defpackage.xx2
    public void e(String str, Exception exc) {
    }

    @Override // defpackage.xx2
    public void d(Throwable th, String str, float f) {
    }
}
