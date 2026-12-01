package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.widget.FrameLayout;
import com.google.android.gms.ads.nativead.NativeAdView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hq2 extends zr2 {
    public final /* synthetic */ NativeAdView b;
    public final /* synthetic */ FrameLayout c;
    public final /* synthetic */ Context d;
    public final /* synthetic */ xq2 e;

    public hq2(xq2 xq2Var, NativeAdView nativeAdView, FrameLayout frameLayout, Context context) {
        this.b = nativeAdView;
        this.c = frameLayout;
        this.d = context;
        this.e = xq2Var;
    }

    @Override // defpackage.zr2
    public final Object a() {
        xq2.g(this.d, "native_ad_view_delegate");
        return new za3("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegate");
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        rt2 qt2Var;
        m81 m81Var = new m81(this.b);
        m81 m81Var2 = new m81(this.c);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        sq2.e(parcelI1, m81Var2);
        Parcel parcelM1 = a23Var.m1(parcelI1, 5);
        IBinder strongBinder = parcelM1.readStrongBinder();
        int i = za3.a;
        if (strongBinder == null) {
            qt2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegate");
            qt2Var = iInterfaceQueryLocalInterface instanceof rt2 ? (rt2) iInterfaceQueryLocalInterface : new qt2(strongBinder);
        }
        parcelM1.recycle();
        return qt2Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        Context context = this.d;
        ns2.a(context);
        boolean zBooleanValue = ((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue();
        FrameLayout frameLayout = this.c;
        NativeAdView nativeAdView = this.b;
        xq2 xq2Var = this.e;
        if (zBooleanValue) {
            try {
                m81 m81Var = new m81(context);
                m81 m81Var2 = new m81(nativeAdView);
                m81 m81Var3 = new m81(frameLayout);
                st2 st2Var = (st2) ((ut2) ia3.k(context, "com.google.android.gms.ads.ChimeraNativeAdViewDelegateCreatorImpl", new qc((byte) 25)));
                Parcel parcelI1 = st2Var.i1();
                sq2.e(parcelI1, m81Var);
                sq2.e(parcelI1, m81Var2);
                sq2.e(parcelI1, m81Var3);
                parcelI1.writeInt(250505300);
                Parcel parcelM1 = st2Var.m1(parcelI1, 1);
                IBinder strongBinder = parcelM1.readStrongBinder();
                parcelM1.recycle();
                int i = za3.a;
                if (strongBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegate");
                return iInterfaceQueryLocalInterface instanceof rt2 ? (rt2) iInterfaceQueryLocalInterface : new qt2(strongBinder);
            } catch (RemoteException | bk3 | NullPointerException e) {
                xx2 xx2VarA = vx2.a(context);
                xq2Var.getClass();
                xx2VarA.e("ClientApiBroker.createNativeAdViewDelegate", e);
                return null;
            }
        }
        du2 du2Var = (du2) xq2Var.d;
        try {
            m81 m81Var4 = new m81(context);
            m81 m81Var5 = new m81(nativeAdView);
            m81 m81Var6 = new m81(frameLayout);
            st2 st2Var2 = (st2) ((ut2) du2Var.c(context));
            Parcel parcelI2 = st2Var2.i1();
            sq2.e(parcelI2, m81Var4);
            sq2.e(parcelI2, m81Var5);
            sq2.e(parcelI2, m81Var6);
            parcelI2.writeInt(250505300);
            Parcel parcelM2 = st2Var2.m1(parcelI2, 1);
            IBinder strongBinder2 = parcelM2.readStrongBinder();
            parcelM2.recycle();
            if (strongBinder2 == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegate");
            return iInterfaceQueryLocalInterface2 instanceof rt2 ? (rt2) iInterfaceQueryLocalInterface2 : new qt2(strongBinder2);
        } catch (RemoteException e2) {
            e = e2;
            li3.f("Could not create remote NativeAdViewDelegate.", e);
            return null;
        } catch (qk1 e3) {
            e = e3;
            li3.f("Could not create remote NativeAdViewDelegate.", e);
            return null;
        }
    }
}
