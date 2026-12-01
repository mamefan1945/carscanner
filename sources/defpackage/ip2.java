package defpackage;

import android.os.Parcel;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ip2 extends bs2 {
    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final void doExecute(Api.AnyClient anyClient) {
        TaskCompletionSource taskCompletionSourceA = gs2.a(this);
        dm3 dm3Var = (dm3) ((e73) anyClient).d();
        p43 p43Var = new p43(null, taskCompletionSourceA);
        Parcel parcelI1 = dm3Var.i1();
        int i = pz2.zza;
        parcelI1.writeStrongBinder(p43Var);
        dm3Var.l1(parcelI1, 67);
    }
}
