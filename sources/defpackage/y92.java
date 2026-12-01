package defpackage;

import java.nio.ByteBuffer;
import java.nio.charset.Charset;
import java.nio.charset.CharsetDecoder;
import java.nio.charset.CharsetEncoder;
import java.nio.charset.StandardCharsets;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y92 {
    public final CharsetEncoder a;
    public final CharsetDecoder b;
    public CharSequence c = null;
    public ByteBuffer d = null;

    public y92() {
        Charset charset = StandardCharsets.UTF_8;
        this.a = charset.newEncoder();
        this.b = charset.newDecoder();
    }
}
