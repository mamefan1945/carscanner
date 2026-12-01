package defpackage;

import android.os.Bundle;
import com.google.android.gms.common.ConnectionResult;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wb3 extends il2 {
    public final /* synthetic */ ne e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public wb3(ne neVar, int i, Bundle bundle) {
        super(neVar, i, bundle);
        this.e = neVar;
    }

    @Override // defpackage.il2
    public final boolean a() {
        this.e.zzc.c(ConnectionResult.RESULT_SUCCESS);
        return true;
    }

    @Override // defpackage.il2
    public final void b(ConnectionResult connectionResult) {
        ne neVar = this.e;
        neVar.zzc.c(connectionResult);
        neVar.h(connectionResult);
    }
}
