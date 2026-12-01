package defpackage;

import com.bumptech.glide.util.pool.StateVerifier;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cy1 extends StateVerifier {
    public volatile boolean a;

    @Override // com.bumptech.glide.util.pool.StateVerifier
    public final void a(boolean z) {
        this.a = z;
    }

    @Override // com.bumptech.glide.util.pool.StateVerifier
    public final void throwIfRecycled() {
        if (this.a) {
            my1.k("Already released");
        }
    }
}
