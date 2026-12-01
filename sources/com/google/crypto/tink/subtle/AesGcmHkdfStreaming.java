package com.google.crypto.tink.subtle;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import defpackage.c5;
import defpackage.c71;
import defpackage.d5;
import defpackage.fy1;
import defpackage.gy1;
import defpackage.iy1;
import defpackage.ly1;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.channels.ReadableByteChannel;
import java.nio.channels.SeekableByteChannel;
import java.nio.channels.WritableByteChannel;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Arrays;
import javax.crypto.spec.GCMParameterSpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmHkdfStreaming extends c71 {
    public final int a;
    public final int b;
    public final int c;
    public final int d;
    public final String e;
    public final byte[] f;

    private AesGcmHkdfStreaming(AesGcmHkdfStreamingKey aesGcmHkdfStreamingKey) throws GeneralSecurityException {
        String str;
        this.f = aesGcmHkdfStreamingKey.getInitialKeyMaterial().toByteArray(InsecureSecretKeyAccess.get());
        if (aesGcmHkdfStreamingKey.getParameters().getHkdfHashType().equals(AesGcmHkdfStreamingParameters.HashType.SHA1)) {
            str = "HmacSha1";
        } else if (aesGcmHkdfStreamingKey.getParameters().getHkdfHashType().equals(AesGcmHkdfStreamingParameters.HashType.SHA256)) {
            str = "HmacSha256";
        } else {
            if (!aesGcmHkdfStreamingKey.getParameters().getHkdfHashType().equals(AesGcmHkdfStreamingParameters.HashType.SHA512)) {
                throw new GeneralSecurityException("Unknown HKDF algorithm " + aesGcmHkdfStreamingKey.getParameters().getHkdfHashType());
            }
            str = "HmacSha512";
        }
        this.e = str;
        this.a = aesGcmHkdfStreamingKey.getParameters().getDerivedAesGcmKeySizeBytes();
        int ciphertextSegmentSizeBytes = aesGcmHkdfStreamingKey.getParameters().getCiphertextSegmentSizeBytes();
        this.b = ciphertextSegmentSizeBytes;
        this.d = 0;
        this.c = ciphertextSegmentSizeBytes - 16;
    }

    public static GCMParameterSpec a(byte[] bArr, long j, boolean z) throws GeneralSecurityException {
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(12);
        byteBufferAllocate.order(ByteOrder.BIG_ENDIAN);
        byteBufferAllocate.put(bArr);
        SubtleUtil.putAsUnsigedInt(byteBufferAllocate, j);
        byteBufferAllocate.put(z ? (byte) 1 : (byte) 0);
        return new GCMParameterSpec(128, byteBufferAllocate.array());
    }

    public static StreamingAead create(AesGcmHkdfStreamingKey aesGcmHkdfStreamingKey) {
        return new AesGcmHkdfStreaming(aesGcmHkdfStreamingKey);
    }

    public long expectedCiphertextSize(long j) {
        long ciphertextOffset = j + ((long) getCiphertextOffset());
        int i = this.c;
        long j2 = (ciphertextOffset / ((long) i)) * ((long) this.b);
        long j3 = ciphertextOffset % ((long) i);
        return j3 > 0 ? j3 + 16 + j2 : j2;
    }

    @Override // defpackage.c71
    public int getCiphertextOffset() {
        return getHeaderLength() + this.d;
    }

    @Override // defpackage.c71
    public int getCiphertextOverhead() {
        return 16;
    }

    @Override // defpackage.c71
    public int getCiphertextSegmentSize() {
        return this.b;
    }

    public int getFirstSegmentOffset() {
        return this.d;
    }

    @Override // defpackage.c71
    public int getHeaderLength() {
        return this.a + 8;
    }

    @Override // defpackage.c71
    public int getPlaintextSegmentSize() {
        return this.c;
    }

    public ReadableByteChannel newDecryptingChannel(ReadableByteChannel readableByteChannel, byte[] bArr) {
        return new fy1(this, readableByteChannel, bArr);
    }

    @Override // com.google.crypto.tink.StreamingAead
    public InputStream newDecryptingStream(InputStream inputStream, byte[] bArr) {
        return new gy1(this, inputStream, bArr);
    }

    @Override // defpackage.c71
    public /* bridge */ /* synthetic */ WritableByteChannel newEncryptingChannel(WritableByteChannel writableByteChannel, byte[] bArr) {
        return super.newEncryptingChannel(writableByteChannel, bArr);
    }

    @Override // com.google.crypto.tink.StreamingAead
    public OutputStream newEncryptingStream(OutputStream outputStream, byte[] bArr) {
        return new iy1(this, outputStream, bArr);
    }

    public SeekableByteChannel newSeekableDecryptingChannel(SeekableByteChannel seekableByteChannel, byte[] bArr) {
        return new ly1(this, seekableByteChannel, bArr);
    }

    @Override // defpackage.c71
    public c5 newStreamSegmentDecrypter() {
        return new c5(this);
    }

    @Override // defpackage.c71
    public d5 newStreamSegmentEncrypter(byte[] bArr) {
        return new d5(this, bArr);
    }

    public AesGcmHkdfStreaming(byte[] bArr, String str, int i, int i2, int i3) throws InvalidAlgorithmParameterException {
        if (bArr.length >= 16 && bArr.length >= i) {
            Validators.validateAesKeySize(i);
            if (i2 > getHeaderLength() + i3 + 16) {
                this.f = Arrays.copyOf(bArr, bArr.length);
                this.e = str;
                this.a = i;
                this.b = i2;
                this.d = i3;
                this.c = i2 - 16;
                return;
            }
            throw new InvalidAlgorithmParameterException("ciphertextSegmentSize too small");
        }
        throw new InvalidAlgorithmParameterException("ikm too short, must be >= " + Math.max(16, i));
    }
}
