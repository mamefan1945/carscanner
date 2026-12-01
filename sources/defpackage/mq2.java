package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mq2 extends bs2 {
    public final /* synthetic */ boolean q;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public mq2(GoogleApiClient googleApiClient, boolean z) {
        super(googleApiClient);
        this.q = z;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final /* bridge */ /* synthetic */ void doExecute(Api.AnyClient anyClient) {
        e73 e73Var = (e73) anyClient;
        if (this.q) {
            e73Var.A(gs2.a(this));
        } else {
            e73Var.B(gs2.a(this));
        }
    }
}
