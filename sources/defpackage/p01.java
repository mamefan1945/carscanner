package defpackage;

import android.util.SparseArray;
import androidx.emoji2.text.TypefaceEmojiRasterizer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p01 {
    public final SparseArray a;
    public TypefaceEmojiRasterizer b;

    public p01(int i) {
        this.a = new SparseArray(i);
    }

    public final void a(TypefaceEmojiRasterizer typefaceEmojiRasterizer, int i, int i2) {
        int codepointAt = typefaceEmojiRasterizer.getCodepointAt(i);
        SparseArray sparseArray = this.a;
        p01 p01Var = (p01) sparseArray.get(codepointAt);
        if (p01Var == null) {
            p01Var = new p01(1);
            sparseArray.put(typefaceEmojiRasterizer.getCodepointAt(i), p01Var);
        }
        if (i2 > i) {
            p01Var.a(typefaceEmojiRasterizer, i + 1, i2);
        } else {
            p01Var.b = typefaceEmojiRasterizer;
        }
    }
}
