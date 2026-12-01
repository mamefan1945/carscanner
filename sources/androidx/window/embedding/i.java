package androidx.window.embedding;

import defpackage.b2;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends EmbeddingBounds.Dimension {
    public final int b;

    public i(int i) {
        super(b2.j(i, "dimension in pixel:"));
        this.b = i;
        if (i >= 1) {
            return;
        }
        jj1.h("Pixel value must be a positive integer.");
        throw null;
    }
}
