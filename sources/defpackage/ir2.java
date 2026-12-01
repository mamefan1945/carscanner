package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.ads.appopen.AppOpenAd;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ir2 extends rq2 {
    public final /* synthetic */ byte a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ ir2(String str, byte b) {
        super(str);
        this.a = b;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        hr2 fr2Var;
        switch (this.a) {
            case 0:
                if (i == 1) {
                    IBinder strongBinder = parcel.readStrongBinder();
                    if (strongBinder == null) {
                        fr2Var = null;
                    } else {
                        IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.appopen.client.IAppOpenAd");
                        fr2Var = iInterfaceQueryLocalInterface instanceof hr2 ? (hr2) iInterfaceQueryLocalInterface : new fr2(strongBinder);
                    }
                    sq2.b(parcel);
                    wq2 wq2Var = (wq2) this;
                    AppOpenAd.AppOpenAdLoadCallback appOpenAdLoadCallback = wq2Var.b;
                    if (appOpenAdLoadCallback != null) {
                        appOpenAdLoadCallback.onAdLoaded(new dr2(fr2Var, wq2Var.c));
                    }
                } else if (i == 2) {
                    parcel.readInt();
                    sq2.b(parcel);
                } else {
                    if (i != 3) {
                        return false;
                    }
                    j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
                    sq2.b(parcel);
                    AppOpenAd.AppOpenAdLoadCallback appOpenAdLoadCallback2 = ((wq2) this).b;
                    if (appOpenAdLoadCallback2 != null) {
                        appOpenAdLoadCallback2.onAdFailedToLoad(j73Var.b());
                    }
                }
                parcel2.writeNoException();
                return true;
            case 1:
                if (i == 1) {
                    String string = parcel.readString();
                    sq2.b(parcel);
                    ((ax2) this).b.onUnconfirmedClickReceived(string);
                } else {
                    if (i != 2) {
                        return false;
                    }
                    ((ax2) this).b.onUnconfirmedClickCancelled();
                }
                parcel2.writeNoException();
                return true;
            default:
                if (i == 1) {
                    IObjectWrapper iObjectWrapperK1 = m81.k1(parcel.readStrongBinder());
                    String string2 = parcel.readString();
                    String string3 = parcel.readString();
                    sq2.b(parcel);
                    boolean zZzf = zzf(iObjectWrapperK1, string2, string3);
                    parcel2.writeNoException();
                    parcel2.writeInt(zZzf ? 1 : 0);
                } else if (i == 2) {
                    IObjectWrapper iObjectWrapperK2 = m81.k1(parcel.readStrongBinder());
                    sq2.b(parcel);
                    zze(iObjectWrapperK2);
                    parcel2.writeNoException();
                } else {
                    if (i != 3) {
                        return false;
                    }
                    IObjectWrapper iObjectWrapperK3 = m81.k1(parcel.readStrongBinder());
                    ol2 ol2Var = (ol2) sq2.a(parcel, ol2.CREATOR);
                    sq2.b(parcel);
                    boolean zZzg = zzg(iObjectWrapperK3, ol2Var);
                    parcel2.writeNoException();
                    parcel2.writeInt(zZzg ? 1 : 0);
                }
                return true;
        }
    }

    public abstract void zze(IObjectWrapper iObjectWrapper);

    public abstract boolean zzf(IObjectWrapper iObjectWrapper, String str, String str2);

    public abstract boolean zzg(IObjectWrapper iObjectWrapper, ol2 ol2Var);
}
