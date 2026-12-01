package defpackage;

import android.os.Parcel;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i53 extends jj2 {
    public final /* synthetic */ Object b;
    public final /* synthetic */ TaskCompletionSource c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public i53(Boolean bool, TaskCompletionSource taskCompletionSource) {
        super("com.google.android.gms.common.api.internal.IStatusCallback", (byte) 0);
        this.b = bool;
        this.c = taskCompletionSource;
    }

    @Override // defpackage.jj2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        Status status = (Status) vj2.a(parcel, Status.CREATOR);
        vj2.b(parcel);
        px2.s(status, this.b, this.c);
        return true;
    }
}
