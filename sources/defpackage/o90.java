package defpackage;

import androidx.emoji2.text.flatbuffer.FlexBuffers;
import androidx.emoji2.text.flatbuffer.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o90 extends b {
    public static final o90 d = new o90(FlexBuffers.a, 1, 1);

    @Override // defpackage.q90
    public final StringBuilder a(StringBuilder sb) {
        sb.append('\"');
        sb.append(this.a.getString(this.b, this.size));
        sb.append('\"');
        return sb;
    }

    @Override // defpackage.q90
    public final String toString() {
        return this.a.getString(this.b, this.size);
    }
}
