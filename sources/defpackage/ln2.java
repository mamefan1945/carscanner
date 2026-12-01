package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ln2 extends gn2 {
    public final /* synthetic */ int a;
    public final /* synthetic */ String b;
    public final /* synthetic */ zzi c;
    public final /* synthetic */ int d;
    public final /* synthetic */ kq2 e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ln2(kq2 kq2Var, zzi zziVar, int i, String str, zzi zziVar2, int i2) {
        super(zziVar);
        this.e = kq2Var;
        this.a = i;
        this.b = str;
        this.c = zziVar2;
        this.d = i2;
    }

    @Override // defpackage.gn2
    public final void zza() {
        kq2 kq2Var = this.e;
        try {
            zl3 zl3Var = (zl3) kq2Var.d.n;
            String str = kq2Var.a;
            int i = this.a;
            String str2 = this.b;
            Bundle bundle = new Bundle();
            bundle.putInt("session_id", i);
            bundle.putString("module_name", str2);
            Bundle bundleH = kq2.h();
            op2 op2Var = new op2(kq2Var, this.c, this.a, this.b, this.d);
            vk3 vk3Var = (vk3) zl3Var;
            Parcel parcelI1 = vk3Var.i1();
            parcelI1.writeString(str);
            int i2 = kh3.a;
            parcelI1.writeInt(1);
            bundle.writeToParcel(parcelI1, 0);
            parcelI1.writeInt(1);
            bundleH.writeToParcel(parcelI1, 0);
            parcelI1.writeStrongBinder(op2Var);
            vk3Var.k1(parcelI1, 7);
        } catch (RemoteException e) {
            kq2.g.c(e, "notifyModuleCompleted", new Object[0]);
        }
    }
}
