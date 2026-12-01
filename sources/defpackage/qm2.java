package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.OutOfContextTestingActivity;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qm2 extends zr2 {
    public final /* synthetic */ OutOfContextTestingActivity b;
    public final /* synthetic */ nv2 c;

    public qm2(OutOfContextTestingActivity outOfContextTestingActivity, nv2 nv2Var) {
        this.b = outOfContextTestingActivity;
        this.c = nv2Var;
    }

    @Override // defpackage.zr2
    public final /* bridge */ /* synthetic */ Object a() {
        xq2.g(this.b, "out_of_context_tester");
        return null;
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        OutOfContextTestingActivity outOfContextTestingActivity = this.b;
        m81 m81Var = new m81(outOfContextTestingActivity);
        ns2.a(outOfContextTestingActivity);
        y53 y53Var = null;
        if (((Boolean) rs2.d.c.a(ns2.zzjp)).booleanValue()) {
            Parcel parcelI1 = a23Var.i1();
            sq2.e(parcelI1, m81Var);
            sq2.e(parcelI1, this.c);
            parcelI1.writeInt(250505300);
            Parcel parcelM1 = a23Var.m1(parcelI1, 17);
            IBinder strongBinder = parcelM1.readStrongBinder();
            if (strongBinder != null) {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IOutOfContextTester");
                y53Var = iInterfaceQueryLocalInterface instanceof y53 ? (y53) iInterfaceQueryLocalInterface : new y53(strongBinder);
            }
            parcelM1.recycle();
        }
        return y53Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        OutOfContextTestingActivity outOfContextTestingActivity = this.b;
        m81 m81Var = new m81(outOfContextTestingActivity);
        ns2.a(outOfContextTestingActivity);
        if (((Boolean) rs2.d.c.a(ns2.zzjp)).booleanValue()) {
            try {
                return ((l63) ia3.k(outOfContextTestingActivity, "com.google.android.gms.ads.DynamiteOutOfContextTesterCreatorImpl", new rc((byte) 21))).s1(m81Var, this.c);
            } catch (RemoteException | bk3 | NullPointerException e) {
                vx2.a(outOfContextTestingActivity).e("ClientApiBroker.getOutOfContextTester", e);
            }
        }
        return null;
    }
}
