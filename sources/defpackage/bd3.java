package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.AdLoadCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bd3 extends rq2 {
    public final AdLoadCallback a;
    public final fv2 b;

    public bd3(AdLoadCallback adLoadCallback, fv2 fv2Var) {
        super("com.google.android.gms.ads.internal.client.IAdLoadCallback");
        this.a = adLoadCallback;
        this.b = fv2Var;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        fv2 fv2Var;
        AdLoadCallback adLoadCallback = this.a;
        if (i != 1) {
            if (i != 2) {
                return false;
            }
            j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
            sq2.b(parcel);
            if (adLoadCallback != null) {
                adLoadCallback.onAdFailedToLoad(j73Var.b());
            }
        } else if (adLoadCallback != null && (fv2Var = this.b) != null) {
            adLoadCallback.onAdLoaded(fv2Var);
        }
        parcel2.writeNoException();
        return true;
    }
}
