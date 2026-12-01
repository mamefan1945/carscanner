package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l23 extends o23 {
    public final /* synthetic */ List q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public l23(GoogleApiClient googleApiClient, List list) {
        super(googleApiClient);
        this.q = list;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final void doExecute(Api.AnyClient anyClient) {
        List list = this.q;
        e03.h(list, "geofence can't be null.");
        e03.b(!list.isEmpty(), "Geofences must contains at least one id.");
        ((e73) anyClient).q(new w83(list, null, ""), s23.a(this));
    }
}
