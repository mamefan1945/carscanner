package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.RemoteException;
import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class du2 extends pe {
    public final /* synthetic */ byte c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ du2(String str, byte b) {
        super(str);
        this.c = b;
    }

    @Override // defpackage.pe
    public final /* synthetic */ Object b(IBinder iBinder) {
        switch (this.c) {
            case 0:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegateCreator");
                return iInterfaceQueryLocalInterface instanceof ut2 ? (ut2) iInterfaceQueryLocalInterface : new st2(iBinder);
            case 1:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface2 = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.overlay.client.IAdOverlayCreator");
                return iInterfaceQueryLocalInterface2 instanceof ox2 ? (ox2) iInterfaceQueryLocalInterface2 : new mx2(iBinder);
            case 2:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface3 = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IMobileAdsSettingManagerCreator");
                return iInterfaceQueryLocalInterface3 instanceof v33 ? (v33) iInterfaceQueryLocalInterface3 : new v33(iBinder);
            case 3:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface4 = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoaderBuilderCreator");
                return iInterfaceQueryLocalInterface4 instanceof yx2 ? (yx2) iInterfaceQueryLocalInterface4 : new yx2(iBinder);
            case 4:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface5 = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManagerCreator");
                return iInterfaceQueryLocalInterface5 instanceof jz2 ? (jz2) iInterfaceQueryLocalInterface5 : new jz2(iBinder);
            default:
                if (iBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface6 = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdPreloaderCreator");
                return iInterfaceQueryLocalInterface6 instanceof i13 ? (i13) iInterfaceQueryLocalInterface6 : new i13(iBinder);
        }
    }

    /* JADX WARN: Code duplicated, block: B:37:0x0094  */
    public yy2 d(Context context, hk3 hk3Var, String str, rv2 rv2Var, int i) {
        Throwable th;
        ns2.a(context);
        if (((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue()) {
            try {
                IBinder iBinderS1 = ((jz2) ia3.k(context, "com.google.android.gms.ads.ChimeraAdManagerCreatorImpl", new gy2((byte) 15))).s1(new m81(context), hk3Var, str, rv2Var, i);
                if (iBinderS1 != null) {
                    IInterface iInterfaceQueryLocalInterface = iBinderS1.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManager");
                    return iInterfaceQueryLocalInterface instanceof yy2 ? (yy2) iInterfaceQueryLocalInterface : new ey2(iBinderS1);
                }
            } catch (RemoteException e) {
                e = e;
                Exception exc = e;
                vx2.a(context).e("AdManagerCreator.newAdManagerByDynamiteLoader", exc);
                li3.g("#007 Could not call remote method.", exc);
                return null;
            } catch (bk3 e2) {
                e = e2;
                Exception exc2 = e;
                vx2.a(context).e("AdManagerCreator.newAdManagerByDynamiteLoader", exc2);
                li3.g("#007 Could not call remote method.", exc2);
                return null;
            } catch (NullPointerException e3) {
                e = e3;
                Exception exc3 = e;
                vx2.a(context).e("AdManagerCreator.newAdManagerByDynamiteLoader", exc3);
                li3.g("#007 Could not call remote method.", exc3);
                return null;
            }
        } else {
            try {
                IBinder iBinderS2 = ((jz2) c(context)).s1(new m81(context), hk3Var, str, rv2Var, i);
                if (iBinderS2 != null) {
                    IInterface iInterfaceQueryLocalInterface2 = iBinderS2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManager");
                    return iInterfaceQueryLocalInterface2 instanceof yy2 ? (yy2) iInterfaceQueryLocalInterface2 : new ey2(iBinderS2);
                }
            } catch (RemoteException e4) {
                e = e4;
                th = e;
                if (li3.h(3)) {
                    Log.d("Ads", "Could not create remote AdManager.", th);
                }
            } catch (qk1 e5) {
                e = e5;
                th = e;
                if (li3.h(3)) {
                    Log.d("Ads", "Could not create remote AdManager.", th);
                }
            }
        }
        return null;
    }
}
