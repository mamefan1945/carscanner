package defpackage;

import android.app.Application;
import android.content.Context;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.rewarded.RewardItem;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.location.LocationSettingsRequest;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.nio.charset.Charset;
import java.util.List;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qw2 implements az0, yl3, x23, RewardItem, OnCompleteListener, RemoteCall, gc3, nk3 {
    public final /* synthetic */ byte a;
    public Object b;

    public qw2(s83 s83Var) {
        this.a = (byte) 10;
        Charset charset = eb3.a;
        this.b = s83Var;
        s83Var.a = this;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        switch (this.a) {
            case 4:
                return new by2(q23.b((l03) this.b));
            default:
                return (Context) ((qw2) this.b).b;
        }
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (this.a) {
            case 8:
                List list = (List) this.b;
                e03.h(list, "geofence can't be null.");
                e03.b(!list.isEmpty(), "Geofences must contains at least one id.");
                e73Var.q(new w83(list, null, ""), taskCompletionSource);
                break;
            default:
                LocationSettingsRequest locationSettingsRequest = (LocationSettingsRequest) this.b;
                e03.b(locationSettingsRequest != null, "locationSettingsRequest can't be null");
                dm3 dm3Var = (dm3) e73Var.d();
                t43 t43Var = new t43(taskCompletionSource, (byte) 0);
                Parcel parcelI1 = dm3Var.i1();
                pz2.b(parcelI1, locationSettingsRequest);
                parcelI1.writeStrongBinder(t43Var);
                parcelI1.writeString(null);
                dm3Var.l1(parcelI1, 63);
                break;
        }
    }

    @Override // defpackage.gc3
    public qc3 b(Class cls) {
        for (int i = 0; i < 2; i++) {
            gc3 gc3Var = ((gc3[]) this.b)[i];
            if (gc3Var.c(cls)) {
                return gc3Var.b(cls);
            }
        }
        gi0.i("No factory is available for message type: ".concat(cls.getName()));
        return null;
    }

    @Override // defpackage.gc3
    public boolean c(Class cls) {
        switch (this.a) {
            case 11:
                for (int i = 0; i < 2; i++) {
                    if (((gc3[]) this.b)[i].c(cls)) {
                        return true;
                    }
                }
                return false;
            default:
                for (int i2 = 0; i2 < 2; i2++) {
                    if (((nk3[]) this.b)[i2].c(cls)) {
                        return true;
                    }
                }
                return false;
        }
    }

    public void d(int i, Object obj, sc3 sc3Var) throws ij1 {
        s83 s83Var = (s83) this.b;
        w53 w53Var = (w53) obj;
        s83Var.m(i, 2);
        s83Var.o(w53Var.c(sc3Var));
        sc3Var.d(w53Var, this);
    }

    public void e(int i, Object obj, bl3 bl3Var) {
        ij3 ij3Var = (ij3) this.b;
        cj3 cj3Var = (cj3) obj;
        ij3Var.r(i, 2);
        ij3Var.t(cj3Var.b(bl3Var));
        bl3Var.h(cj3Var, this);
    }

    @Override // defpackage.az0
    public void f(AdError adError) {
        switch (this.a) {
            case 0:
                try {
                    gw2 gw2Var = (gw2) this.b;
                    j73 j73VarA = adError.a();
                    Parcel parcelI1 = gw2Var.i1();
                    sq2.c(parcelI1, j73VarA);
                    gw2Var.n1(parcelI1, 4);
                } catch (RemoteException e) {
                    li3.d("", e);
                    return;
                }
                break;
            case 1:
                try {
                    ew2 ew2Var = (ew2) this.b;
                    j73 j73VarA2 = adError.a();
                    Parcel parcelI2 = ew2Var.i1();
                    sq2.c(parcelI2, j73VarA2);
                    ew2Var.n1(parcelI2, 4);
                } catch (RemoteException e2) {
                    li3.d("", e2);
                }
                break;
            default:
                try {
                    iw2 iw2Var = (iw2) this.b;
                    j73 j73VarA3 = adError.a();
                    Parcel parcelI3 = iw2Var.i1();
                    sq2.c(parcelI3, j73VarA3);
                    iw2Var.n1(parcelI3, 4);
                } catch (RemoteException e3) {
                    li3.d("", e3);
                    return;
                }
                break;
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardItem
    public int getAmount() {
        jy2 jy2Var = (jy2) this.b;
        if (jy2Var != null) {
            try {
                Parcel parcelM1 = jy2Var.m1(jy2Var.i1(), 2);
                int i = parcelM1.readInt();
                parcelM1.recycle();
                return i;
            } catch (RemoteException e) {
                li3.f("Could not forward getAmount to RewardItem", e);
            }
        }
        return 0;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardItem
    public String getType() {
        jy2 jy2Var = (jy2) this.b;
        if (jy2Var != null) {
            try {
                Parcel parcelM1 = jy2Var.m1(jy2Var.i1(), 1);
                String string = parcelM1.readString();
                parcelM1.recycle();
                return string;
            } catch (RemoteException e) {
                li3.f("Could not forward getType to RewardItem", e);
            }
        }
        return null;
    }

    @Override // com.google.android.gms.tasks.OnCompleteListener
    public /* synthetic */ void onComplete(Task task) {
        o23 o23Var = (o23) this.b;
        if (task.isSuccessful()) {
            o23Var.a(Status.RESULT_SUCCESS);
            return;
        }
        if (task.isCanceled()) {
            o23Var.setFailedResult(Status.RESULT_CANCELED);
            return;
        }
        Exception exception = task.getException();
        if (exception instanceof r7) {
            o23Var.setFailedResult(((r7) exception).a());
        } else {
            o23Var.setFailedResult(Status.RESULT_INTERNAL_ERROR);
        }
    }

    @Override // defpackage.yl3
    public Object zzb() {
        switch (this.a) {
            case 3:
                Executor executor = w33.zzb;
                gw.v(executor);
                return new kw2((cn2) this.b, executor);
            case 6:
                return new mz2((Application) ((yl3) this.b).zzb());
            default:
                xl3 xl3Var = (xl3) this.b;
                if (xl3Var != null) {
                    return xl3Var.zzb();
                }
                throw new IllegalStateException();
        }
    }

    public /* synthetic */ qw2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public /* synthetic */ qw2() {
        this.a = (byte) 15;
    }

    public qw2(ij3 ij3Var) {
        this.a = (byte) 13;
        Charset charset = zj3.a;
        this.b = ij3Var;
        ij3Var.a = this;
    }

    @Override // defpackage.nk3
    /* JADX INFO: renamed from: b, reason: collision with other method in class */
    public uk3 mo73b(Class cls) {
        for (int i = 0; i < 2; i++) {
            nk3 nk3Var = ((nk3[]) this.b)[i];
            if (nk3Var.c(cls)) {
                return nk3Var.mo73b(cls);
            }
        }
        gi0.i("No factory is available for message type: ".concat(cls.getName()));
        return null;
    }
}
