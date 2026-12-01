package androidx.emoji2.text.flatbuffer;

import defpackage.q90;
import defpackage.zi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b extends q90 {
    protected final int size;

    public b(zi1 zi1Var, int i, int i2) {
        super(zi1Var, i, i2);
        this.size = (int) FlexBuffers.c(zi1Var, i - i2, i2);
    }
}
