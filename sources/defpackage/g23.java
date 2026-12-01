package defpackage;

import android.app.PendingIntent;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g23 extends o23 {
    public final /* synthetic */ PendingIntent q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g23(GoogleApiClient googleApiClient, PendingIntent pendingIntent) {
        super(googleApiClient);
        this.q = pendingIntent;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final void doExecute(Api.AnyClient anyClient) {
        PendingIntent pendingIntent = this.q;
        e03.h(pendingIntent, "PendingIntent can not be null.");
        ((e73) anyClient).q(new w83(null, pendingIntent, ""), s23.a(this));
    }
}
