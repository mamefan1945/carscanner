package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nn2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ nv2 c;

    public nn2(Context context, nv2 nv2Var) {
        this.b = context;
        this.c = nv2Var;
    }

    @Override // defpackage.zr2
    public final /* bridge */ /* synthetic */ Object a() {
        return null;
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        dx2 bx2Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        sq2.e(parcelI1, this.c);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 15);
        IBinder strongBinder = parcelM1.readStrongBinder();
        int i = cx2.a;
        if (strongBinder == null) {
            bx2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.offline.IOfflineUtils");
            bx2Var = iInterfaceQueryLocalInterface instanceof dx2 ? (dx2) iInterfaceQueryLocalInterface : new bx2(strongBinder);
        }
        parcelM1.recycle();
        return bx2Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        Context context = this.b;
        m81 m81Var = new m81(context);
        try {
            return ((ex2) ((gx2) ia3.k(context, "com.google.android.gms.ads.DynamiteOfflineUtilsCreatorImpl", new qc((byte) 23)))).s1(m81Var, this.c);
        } catch (RemoteException | bk3 | NullPointerException unused) {
            return null;
        }
    }
}
