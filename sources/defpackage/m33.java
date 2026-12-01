package defpackage;

import android.os.Parcel;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.location.LocationSettingsRequest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m33 extends s33 {
    public final /* synthetic */ LocationSettingsRequest q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public m33(GoogleApiClient googleApiClient, LocationSettingsRequest locationSettingsRequest) {
        super(mu2.zzb, googleApiClient);
        this.q = locationSettingsRequest;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final void doExecute(Api.AnyClient anyClient) {
        LocationSettingsRequest locationSettingsRequest = this.q;
        e03.b(locationSettingsRequest != null, "locationSettingsRequest can't be null");
        dm3 dm3Var = (dm3) ((e73) anyClient).d();
        t43 t43Var = new t43(this, (byte) 1);
        Parcel parcelI1 = dm3Var.i1();
        pz2.b(parcelI1, locationSettingsRequest);
        parcelI1.writeStrongBinder(t43Var);
        parcelI1.writeString(null);
        dm3Var.l1(parcelI1, 63);
    }
}
