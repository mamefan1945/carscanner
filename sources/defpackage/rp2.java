package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rp2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ nv2 c;
    public final /* synthetic */ xq2 d;

    public rp2(xq2 xq2Var, Context context, nv2 nv2Var) {
        this.b = context;
        this.c = nv2Var;
        this.d = xq2Var;
    }

    @Override // defpackage.zr2
    public final /* bridge */ /* synthetic */ Object a() {
        xq2.g(this.b, "ads_preloader");
        return null;
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        q03 q03Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        nv2 nv2Var = this.c;
        sq2.e(parcelI1, nv2Var);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 18);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            q03Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdPreloader");
            q03Var = iInterfaceQueryLocalInterface instanceof q03 ? (q03) iInterfaceQueryLocalInterface : new q03(strongBinder);
        }
        parcelM1.recycle();
        Parcel parcelI2 = q03Var.i1();
        sq2.e(parcelI2, nv2Var);
        q03Var.n1(parcelI2, 8);
        return q03Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        q03 q03Var;
        q03 q03Var2;
        Context context = this.b;
        m81 m81Var = new m81(context);
        ns2.a(context);
        boolean zBooleanValue = ((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue();
        xq2 xq2Var = this.d;
        nv2 nv2Var = this.c;
        if (!zBooleanValue) {
            du2 du2Var = (du2) xq2Var.f;
            try {
                m81 m81Var2 = new m81(context);
                i13 i13Var = (i13) du2Var.c(context);
                Parcel parcelI1 = i13Var.i1();
                sq2.e(parcelI1, m81Var2);
                sq2.e(parcelI1, nv2Var);
                parcelI1.writeInt(250505300);
                Parcel parcelM1 = i13Var.m1(parcelI1, 1);
                IBinder strongBinder = parcelM1.readStrongBinder();
                parcelM1.recycle();
                if (strongBinder == null) {
                    q03Var2 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdPreloader");
                    q03Var2 = iInterfaceQueryLocalInterface instanceof q03 ? (q03) iInterfaceQueryLocalInterface : new q03(strongBinder);
                }
                Parcel parcelI2 = q03Var2.i1();
                sq2.e(parcelI2, nv2Var);
                q03Var2.n1(parcelI2, 8);
                return q03Var2;
            } catch (RemoteException e) {
                e = e;
                li3.f("Could not get remote AdPreloaderCreator.", e);
                return null;
            } catch (qk1 e2) {
                e = e2;
                li3.f("Could not get remote AdPreloaderCreator.", e);
                return null;
            }
        }
        try {
            i13 i13Var2 = (i13) ia3.k(context, "com.google.android.gms.ads.ChimeraAdPreloaderCreatorImpl", new qc((byte) 24));
            Parcel parcelI3 = i13Var2.i1();
            sq2.e(parcelI3, m81Var);
            sq2.e(parcelI3, nv2Var);
            parcelI3.writeInt(250505300);
            Parcel parcelM2 = i13Var2.m1(parcelI3, 1);
            IBinder strongBinder2 = parcelM2.readStrongBinder();
            parcelM2.recycle();
            if (strongBinder2 == null) {
                q03Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdPreloader");
                q03Var = iInterfaceQueryLocalInterface2 instanceof q03 ? (q03) iInterfaceQueryLocalInterface2 : new q03(strongBinder2);
            }
            Parcel parcelI4 = q03Var.i1();
            sq2.e(parcelI4, nv2Var);
            q03Var.n1(parcelI4, 8);
            return q03Var;
        } catch (RemoteException e3) {
            e = e3;
            xx2 xx2VarA = vx2.a(context);
            xq2Var.getClass();
            xx2VarA.e("ClientApiBroker.getAdPreloader", e);
            return null;
        } catch (bk3 e4) {
            e = e4;
            xx2 xx2VarA2 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA2.e("ClientApiBroker.getAdPreloader", e);
            return null;
        } catch (NullPointerException e5) {
            e = e5;
            xx2 xx2VarA3 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA3.e("ClientApiBroker.getAdPreloader", e);
            return null;
        }
    }
}
