package defpackage;

import androidx.emoji2.text.TypefaceEmojiRasterizer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k40 implements j40 {
    public final int a;
    public int start = -1;
    public int end = -1;

    public k40(int i) {
        this.a = i;
    }

    @Override // defpackage.j40
    public final boolean e(CharSequence charSequence, int i, int i2, TypefaceEmojiRasterizer typefaceEmojiRasterizer) {
        int i3 = this.a;
        if (i > i3 || i3 >= i2) {
            return i2 <= i3;
        }
        this.start = i;
        this.end = i2;
        return false;
    }

    @Override // defpackage.j40
    public final Object a() {
        return this;
    }
}
