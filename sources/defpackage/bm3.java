package defpackage;

import android.os.Parcel;
import com.google.android.gms.common.internal.ICancelToken;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bm3 extends bj2 implements ICancelToken {
    @Override // com.google.android.gms.common.internal.ICancelToken
    public final void cancel() {
        Parcel parcelI1 = i1();
        try {
            this.b.transact(2, parcelI1, null, 1);
        } finally {
            parcelI1.recycle();
        }
    }
}
