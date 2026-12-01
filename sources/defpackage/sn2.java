package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sn2 extends gn2 {
    public final /* synthetic */ int a;
    public final /* synthetic */ zzi b;
    public final /* synthetic */ kq2 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public sn2(kq2 kq2Var, zzi zziVar, int i, zzi zziVar2) {
        super(zziVar);
        this.c = kq2Var;
        this.a = i;
        this.b = zziVar2;
    }

    @Override // defpackage.gn2
    public final void zza() {
        kq2 kq2Var = this.c;
        try {
            zl3 zl3Var = (zl3) kq2Var.d.n;
            String str = kq2Var.a;
            int i = this.a;
            Bundle bundle = new Bundle();
            bundle.putInt("session_id", i);
            Bundle bundleH = kq2.h();
            so2 so2Var = new so2(kq2Var, this.b, (byte) 3);
            vk3 vk3Var = (vk3) zl3Var;
            Parcel parcelI1 = vk3Var.i1();
            parcelI1.writeString(str);
            int i2 = kh3.a;
            parcelI1.writeInt(1);
            bundle.writeToParcel(parcelI1, 0);
            parcelI1.writeInt(1);
            bundleH.writeToParcel(parcelI1, 0);
            parcelI1.writeStrongBinder(so2Var);
            vk3Var.k1(parcelI1, 9);
        } catch (RemoteException e) {
            kq2.g.c(e, "notifySessionFailed", new Object[0]);
        }
    }
}
