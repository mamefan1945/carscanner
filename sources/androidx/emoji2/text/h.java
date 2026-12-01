package androidx.emoji2.text;

import android.text.Spannable;
import android.text.SpannableString;
import defpackage.e92;
import defpackage.j40;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h implements j40 {
    public final EmojiCompat.SpanFactory a;
    public e92 spannable;

    public h(e92 e92Var, EmojiCompat.SpanFactory spanFactory) {
        this.spannable = e92Var;
        this.a = spanFactory;
    }

    @Override // defpackage.j40
    public final Object a() {
        return this.spannable;
    }

    @Override // defpackage.j40
    public final boolean e(CharSequence charSequence, int i, int i2, TypefaceEmojiRasterizer typefaceEmojiRasterizer) {
        if (typefaceEmojiRasterizer.isPreferredSystemRender()) {
            return true;
        }
        if (this.spannable == null) {
            this.spannable = new e92(charSequence instanceof Spannable ? (Spannable) charSequence : new SpannableString(charSequence));
        }
        this.spannable.setSpan(this.a.createSpan(typefaceEmojiRasterizer), i, i2, 33);
        return true;
    }
}
