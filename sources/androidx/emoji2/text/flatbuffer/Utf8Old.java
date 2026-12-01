package androidx.emoji2.text.flatbuffer;

import defpackage.po;
import defpackage.y92;
import java.nio.ByteBuffer;
import java.nio.CharBuffer;
import java.nio.charset.CharacterCodingException;
import java.nio.charset.CharsetDecoder;
import java.nio.charset.CoderResult;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Utf8Old extends Utf8 {
    public static final ThreadLocal b = ThreadLocal.withInitial(new po((byte) 5));

    @Override // androidx.emoji2.text.flatbuffer.Utf8
    public String decodeUtf8(ByteBuffer byteBuffer, int i, int i2) {
        CharsetDecoder charsetDecoder = ((y92) b.get()).b;
        charsetDecoder.reset();
        ByteBuffer byteBufferDuplicate = byteBuffer.duplicate();
        byteBufferDuplicate.position(i);
        byteBufferDuplicate.limit(i + i2);
        try {
            return charsetDecoder.decode(byteBufferDuplicate).toString();
        } catch (CharacterCodingException e) {
            throw new IllegalArgumentException("Bad encoding", e);
        }
    }

    @Override // androidx.emoji2.text.flatbuffer.Utf8
    public void encodeUtf8(CharSequence charSequence, ByteBuffer byteBuffer) {
        y92 y92Var = (y92) b.get();
        if (y92Var.c != charSequence) {
            encodedLength(charSequence);
        }
        byteBuffer.put(y92Var.d);
    }

    @Override // androidx.emoji2.text.flatbuffer.Utf8
    public int encodedLength(CharSequence charSequence) {
        y92 y92Var = (y92) b.get();
        int iMaxBytesPerChar = (int) (y92Var.a.maxBytesPerChar() * charSequence.length());
        ByteBuffer byteBuffer = y92Var.d;
        if (byteBuffer == null || byteBuffer.capacity() < iMaxBytesPerChar) {
            y92Var.d = ByteBuffer.allocate(Math.max(128, iMaxBytesPerChar));
        }
        y92Var.d.clear();
        y92Var.c = charSequence;
        CoderResult coderResultEncode = y92Var.a.encode(charSequence instanceof CharBuffer ? (CharBuffer) charSequence : CharBuffer.wrap(charSequence), y92Var.d, true);
        if (coderResultEncode.isError()) {
            try {
                coderResultEncode.throwException();
            } catch (CharacterCodingException e) {
                throw new IllegalArgumentException("bad character encoding", e);
            }
        }
        y92Var.d.flip();
        return y92Var.d.remaining();
    }
}
