package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.MuteThisAdListener;
import com.google.android.gms.ads.MuteThisAdReason;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.nativead.NativeAd;
import com.google.android.gms.dynamic.IObjectWrapper;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yw2 extends NativeAd {
    public final bu2 a;
    public final xw2 c;
    public final ww2 d;
    public final ArrayList b = new ArrayList();
    public final ArrayList e = new ArrayList();

    public yw2(bu2 bu2Var) {
        xw2 xw2Var;
        a53 v43Var;
        kt2 jt2Var;
        this.a = bu2Var;
        int i = 0;
        ww2 ww2Var = null;
        try {
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 3);
            ArrayList arrayList = parcelM1.readArrayList(sq2.a);
            parcelM1.recycle();
            if (arrayList != null) {
                int size = arrayList.size();
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    if (obj instanceof IBinder) {
                        IBinder iBinder = (IBinder) obj;
                        int i3 = gt2.f;
                        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
                        jt2Var = iInterfaceQueryLocalInterface instanceof kt2 ? (kt2) iInterfaceQueryLocalInterface : new jt2(iBinder);
                    } else {
                        jt2Var = null;
                    }
                    if (jt2Var != null) {
                        this.b.add(new xw2(jt2Var));
                    }
                }
            }
        } catch (RemoteException e) {
            li3.d("", e);
        }
        try {
            bu2 bu2Var2 = this.a;
            Parcel parcelM2 = bu2Var2.m1(bu2Var2.i1(), 23);
            ArrayList arrayList2 = parcelM2.readArrayList(sq2.a);
            parcelM2.recycle();
            if (arrayList2 != null) {
                int size2 = arrayList2.size();
                while (i < size2) {
                    Object obj2 = arrayList2.get(i);
                    i++;
                    if (obj2 instanceof IBinder) {
                        IBinder iBinder2 = (IBinder) obj2;
                        int i4 = x43.a;
                        IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IMuteThisAdReason");
                        v43Var = iInterfaceQueryLocalInterface2 instanceof a53 ? (a53) iInterfaceQueryLocalInterface2 : new v43(iBinder2, "com.google.android.gms.ads.internal.client.IMuteThisAdReason", (byte) 5);
                    } else {
                        v43Var = null;
                    }
                    if (v43Var != null) {
                        this.e.add(new f53(v43Var));
                    }
                }
            }
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
        try {
            kt2 kt2VarU1 = this.a.u1();
            xw2Var = kt2VarU1 != null ? new xw2(kt2VarU1) : null;
        } catch (RemoteException e3) {
            li3.d("", e3);
        }
        this.c = xw2Var;
        try {
            if (this.a.t1() != null) {
                ww2Var = new ww2(this.a.t1());
            }
        } catch (RemoteException e4) {
            li3.d("", e4);
        }
        this.d = ww2Var;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void cancelUnconfirmedClick() {
        try {
            bu2 bu2Var = this.a;
            bu2Var.n1(bu2Var.i1(), 22);
        } catch (RemoteException e) {
            li3.d("Failed to cancelUnconfirmedClick", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void destroy() {
        try {
            bu2 bu2Var = this.a;
            bu2Var.n1(bu2Var.i1(), 13);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void enableCustomClickGesture() {
        try {
            bu2 bu2Var = this.a;
            bu2Var.n1(bu2Var.i1(), 27);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final NativeAd.AdChoicesInfo getAdChoicesInfo() {
        return this.d;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getAdvertiser() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 7);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getBody() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 4);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getCallToAction() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 6);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final Bundle getExtras() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 20);
            Bundle bundle = (Bundle) sq2.a(parcelM1, Bundle.CREATOR);
            parcelM1.recycle();
            if (bundle != null) {
                return bundle;
            }
        } catch (RemoteException e) {
            li3.d("", e);
        }
        return new Bundle();
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getHeadline() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 2);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final NativeAd.Image getIcon() {
        return this.c;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final List getImages() {
        return this.b;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final List getMuteThisAdReasons() {
        return this.e;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getPrice() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 10);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final ResponseInfo getResponseInfo() {
        y63 y63VarH1;
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 31);
            y63VarH1 = u63.h1(parcelM1.readStrongBinder());
            parcelM1.recycle();
        } catch (RemoteException e) {
            li3.d("", e);
            y63VarH1 = null;
        }
        if (y63VarH1 != null) {
            return new ResponseInfo(y63VarH1);
        }
        return null;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final Double getStarRating() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 8);
            double d = parcelM1.readDouble();
            parcelM1.recycle();
            if (d == -1.0d) {
                return null;
            }
            return Double.valueOf(d);
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final String getStore() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 9);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final boolean isCustomClickGestureEnabled() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 30);
            ClassLoader classLoader = sq2.a;
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.d("", e);
            return false;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final boolean isCustomMuteThisAdEnabled() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 24);
            ClassLoader classLoader = sq2.a;
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.d("", e);
            return false;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void muteThisAd(MuteThisAdReason muteThisAdReason) {
        bu2 bu2Var = this.a;
        try {
            try {
                Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 24);
                ClassLoader classLoader = sq2.a;
                boolean z = parcelM1.readInt() != 0;
                parcelM1.recycle();
                if (z) {
                    if (muteThisAdReason == null) {
                        Parcel parcelI1 = bu2Var.i1();
                        sq2.e(parcelI1, null);
                        bu2Var.n1(parcelI1, 25);
                        return;
                    } else {
                        if (!(muteThisAdReason instanceof f53)) {
                            li3.c("Use mute reason from UnifiedNativeAd.getMuteThisAdReasons() or null");
                            return;
                        }
                        a53 a53Var = ((f53) muteThisAdReason).b;
                        Parcel parcelI2 = bu2Var.i1();
                        sq2.e(parcelI2, a53Var);
                        bu2Var.n1(parcelI2, 25);
                        return;
                    }
                }
            } catch (RemoteException e) {
                li3.d("", e);
            }
            li3.c("Ad is not custom mute enabled");
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void performClick(Bundle bundle) {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelI1 = bu2Var.i1();
            sq2.c(parcelI1, bundle);
            bu2Var.n1(parcelI1, 15);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void recordCustomClickGesture() {
        try {
            bu2 bu2Var = this.a;
            bu2Var.n1(bu2Var.i1(), 28);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void recordEvent(Bundle bundle) {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelI1 = bu2Var.i1();
            sq2.c(parcelI1, bundle);
            bu2Var.n1(parcelI1, 33);
        } catch (RemoteException e) {
            li3.d("Failed to record native event", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final boolean recordImpression(Bundle bundle) {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelI1 = bu2Var.i1();
            sq2.c(parcelI1, bundle);
            Parcel parcelM1 = bu2Var.m1(parcelI1, 16);
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.d("", e);
            return false;
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void reportTouchEvent(Bundle bundle) {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelI1 = bu2Var.i1();
            sq2.c(parcelI1, bundle);
            bu2Var.n1(parcelI1, 17);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void setMuteThisAdListener(MuteThisAdListener muteThisAdListener) {
        try {
            bu2 bu2Var = this.a;
            tr2 tr2Var = new tr2(muteThisAdListener);
            Parcel parcelI1 = bu2Var.i1();
            sq2.e(parcelI1, tr2Var);
            bu2Var.n1(parcelI1, 26);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        try {
            bu2 bu2Var = this.a;
            tr2 tr2Var = new tr2(onPaidEventListener);
            Parcel parcelI1 = bu2Var.i1();
            sq2.e(parcelI1, tr2Var);
            bu2Var.n1(parcelI1, 32);
        } catch (RemoteException e) {
            li3.d("Failed to setOnPaidEventListener", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final void setUnconfirmedClickListener(NativeAd.UnconfirmedClickListener unconfirmedClickListener) {
        try {
            bu2 bu2Var = this.a;
            ax2 ax2Var = new ax2(unconfirmedClickListener);
            Parcel parcelI1 = bu2Var.i1();
            sq2.e(parcelI1, ax2Var);
            bu2Var.n1(parcelI1, 21);
        } catch (RemoteException e) {
            li3.d("Failed to setUnconfirmedClickListener", e);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd
    public final Object zza() {
        try {
            bu2 bu2Var = this.a;
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 18);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelM1.readStrongBinder());
            parcelM1.recycle();
            return iObjectWrapperK1;
        } catch (RemoteException e) {
            li3.d("", e);
            return null;
        }
    }
}
