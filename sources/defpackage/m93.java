package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.AdInspectorError;
import com.google.android.gms.ads.OnAdInspectorClosedListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m93 extends rq2 {
    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
        sq2.b(parcel);
        OnAdInspectorClosedListener onAdInspectorClosedListener = s93.e().h;
        if (onAdInspectorClosedListener != null) {
            onAdInspectorClosedListener.onAdInspectorClosed(j73Var == null ? null : new AdInspectorError(j73Var.zza, j73Var.zzb, j73Var.zzc));
        }
        parcel2.writeNoException();
        return true;
    }
}
