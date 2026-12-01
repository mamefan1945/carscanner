package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.location.LocationListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class aq2 extends bs2 {
    public final /* synthetic */ LocationListener q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public aq2(GoogleApiClient googleApiClient, LocationListener locationListener) {
        super(googleApiClient);
        this.q = locationListener;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final /* bridge */ /* synthetic */ void doExecute(Api.AnyClient anyClient) {
        ((e73) anyClient).x(a.c(this.q, "LocationListener"), true, gs2.a(this));
    }
}
