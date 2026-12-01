package defpackage;

import android.location.Location;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uq2 extends bs2 {
    public final /* synthetic */ Location q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public uq2(GoogleApiClient googleApiClient, Location location) {
        super(googleApiClient);
        this.q = location;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final /* bridge */ /* synthetic */ void doExecute(Api.AnyClient anyClient) {
        ((e73) anyClient).m(this.q, gs2.a(this));
    }
}
