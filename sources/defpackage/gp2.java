package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gp2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ String c;
    public final /* synthetic */ nv2 d;
    public final /* synthetic */ xq2 e;

    public gp2(xq2 xq2Var, Context context, String str, nv2 nv2Var) {
        this.b = context;
        this.c = str;
        this.d = nv2Var;
        this.e = xq2Var;
    }

    @Override // defpackage.zr2
    public final Object a() {
        xq2.g(this.b, "native_ad");
        return new qa3();
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        ux2 tw2Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        parcelI1.writeString(this.c);
        sq2.e(parcelI1, this.d);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 3);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            tw2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoaderBuilder");
            tw2Var = iInterfaceQueryLocalInterface instanceof ux2 ? (ux2) iInterfaceQueryLocalInterface : new tw2(strongBinder);
        }
        parcelM1.recycle();
        return tw2Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        Context context = this.b;
        ns2.a(context);
        boolean zBooleanValue = ((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue();
        nv2 nv2Var = this.d;
        String str = this.c;
        xq2 xq2Var = this.e;
        if (!zBooleanValue) {
            du2 du2Var = (du2) xq2Var.b;
            try {
                m81 m81Var = new m81(context);
                yx2 yx2Var = (yx2) du2Var.c(context);
                Parcel parcelI1 = yx2Var.i1();
                sq2.e(parcelI1, m81Var);
                parcelI1.writeString(str);
                sq2.e(parcelI1, nv2Var);
                parcelI1.writeInt(250505300);
                Parcel parcelM1 = yx2Var.m1(parcelI1, 1);
                IBinder strongBinder = parcelM1.readStrongBinder();
                parcelM1.recycle();
                if (strongBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoaderBuilder");
                return iInterfaceQueryLocalInterface instanceof ux2 ? (ux2) iInterfaceQueryLocalInterface : new tw2(strongBinder);
            } catch (RemoteException e) {
                e = e;
                li3.f("Could not create remote builder for AdLoader.", e);
                return null;
            } catch (qk1 e2) {
                e = e2;
                li3.f("Could not create remote builder for AdLoader.", e);
                return null;
            }
        }
        try {
            m81 m81Var2 = new m81(context);
            yx2 yx2Var2 = (yx2) ia3.k(context, "com.google.android.gms.ads.ChimeraAdLoaderBuilderCreatorImpl", new rc((byte) 23));
            Parcel parcelI2 = yx2Var2.i1();
            sq2.e(parcelI2, m81Var2);
            parcelI2.writeString(str);
            sq2.e(parcelI2, nv2Var);
            parcelI2.writeInt(250505300);
            Parcel parcelM2 = yx2Var2.m1(parcelI2, 1);
            IBinder strongBinder2 = parcelM2.readStrongBinder();
            parcelM2.recycle();
            if (strongBinder2 == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoaderBuilder");
            return iInterfaceQueryLocalInterface2 instanceof ux2 ? (ux2) iInterfaceQueryLocalInterface2 : new tw2(strongBinder2);
        } catch (RemoteException e3) {
            e = e3;
            xx2 xx2VarA = vx2.a(context);
            xq2Var.getClass();
            xx2VarA.e("ClientApiBroker.createAdLoaderBuilder", e);
            return null;
        } catch (bk3 e4) {
            e = e4;
            xx2 xx2VarA2 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA2.e("ClientApiBroker.createAdLoaderBuilder", e);
            return null;
        } catch (NullPointerException e5) {
            e = e5;
            xx2 xx2VarA3 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA3.e("ClientApiBroker.createAdLoaderBuilder", e);
            return null;
        }
    }
}
