package com.google.crypto.tink.subtle;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKey;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingParameters;
import defpackage.b2;
import defpackage.c71;
import defpackage.fy1;
import defpackage.gy1;
import defpackage.iy1;
import defpackage.ly1;
import defpackage.n4;
import defpackage.o4;
import defpackage.p5;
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

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacStreaming extends c71 {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public final int a;
    public final String b;
    public final int c;
    public final int d;
    public final int e;
    public final int f;
    public final String g;
    public final byte[] h;

    private AesCtrHmacStreaming(AesCtrHmacStreamingKey aesCtrHmacStreamingKey) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use AES-CTR-HMAC streaming in FIPS-mode.");
            throw null;
        }
        this.h = aesCtrHmacStreamingKey.getInitialKeyMaterial().toByteArray(InsecureSecretKeyAccess.get());
        AesCtrHmacStreamingParameters.HashType hkdfHashType = aesCtrHmacStreamingKey.getParameters().getHkdfHashType();
        AesCtrHmacStreamingParameters.HashType hashType = AesCtrHmacStreamingParameters.HashType.SHA1;
        String str = "HmacSha512";
        this.g = hkdfHashType.equals(hashType) ? "HmacSha1" : aesCtrHmacStreamingKey.getParameters().getHkdfHashType().equals(AesCtrHmacStreamingParameters.HashType.SHA256) ? "HmacSha256" : aesCtrHmacStreamingKey.getParameters().getHkdfHashType().equals(AesCtrHmacStreamingParameters.HashType.SHA512) ? "HmacSha512" : "";
        this.a = aesCtrHmacStreamingKey.getParameters().getDerivedKeySizeBytes();
        if (aesCtrHmacStreamingKey.getParameters().getHmacHashType().equals(hashType)) {
            str = "HmacSha1";
        } else if (aesCtrHmacStreamingKey.getParameters().getHmacHashType().equals(AesCtrHmacStreamingParameters.HashType.SHA256)) {
            str = "HmacSha256";
        } else if (!aesCtrHmacStreamingKey.getParameters().getHmacHashType().equals(AesCtrHmacStreamingParameters.HashType.SHA512)) {
            str = "";
        }
        this.b = str;
        int hmacTagSizeBytes = aesCtrHmacStreamingKey.getParameters().getHmacTagSizeBytes();
        this.c = hmacTagSizeBytes;
        int ciphertextSegmentSizeBytes = aesCtrHmacStreamingKey.getParameters().getCiphertextSegmentSizeBytes();
        this.d = ciphertextSegmentSizeBytes;
        this.f = 0;
        this.e = ciphertextSegmentSizeBytes - hmacTagSizeBytes;
    }

    public static byte[] a(byte[] bArr, long j, boolean z) throws GeneralSecurityException {
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(16);
        byteBufferAllocate.order(ByteOrder.BIG_ENDIAN);
        byteBufferAllocate.put(bArr);
        SubtleUtil.putAsUnsigedInt(byteBufferAllocate, j);
        byteBufferAllocate.put(z ? (byte) 1 : (byte) 0);
        byteBufferAllocate.putInt(0);
        return byteBufferAllocate.array();
    }

    public static StreamingAead create(AesCtrHmacStreamingKey aesCtrHmacStreamingKey) {
        return new AesCtrHmacStreaming(aesCtrHmacStreamingKey);
    }

    public long expectedCiphertextSize(long j) {
        long ciphertextOffset = j + ((long) getCiphertextOffset());
        int i = this.e;
        long j2 = (ciphertextOffset / ((long) i)) * ((long) this.d);
        long j3 = ciphertextOffset % ((long) i);
        return j3 > 0 ? j3 + ((long) this.c) + j2 : j2;
    }

    @Override // defpackage.c71
    public int getCiphertextOffset() {
        return getHeaderLength() + this.f;
    }

    @Override // defpackage.c71
    public int getCiphertextOverhead() {
        return this.c;
    }

    @Override // defpackage.c71
    public int getCiphertextSegmentSize() {
        return this.d;
    }

    public int getFirstSegmentOffset() {
        return this.f;
    }

    @Override // defpackage.c71
    public int getHeaderLength() {
        return this.a + 8;
    }

    @Override // defpackage.c71
    public int getPlaintextSegmentSize() {
        return this.e;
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
    public n4 newStreamSegmentDecrypter() {
        return new n4(this);
    }

    @Override // defpackage.c71
    public o4 newStreamSegmentEncrypter(byte[] bArr) {
        return new o4(this, bArr);
    }

    public AesCtrHmacStreaming(byte[] bArr, String str, int i, String str2, int i2, int i3, int i4) throws GeneralSecurityException {
        if (FIPS.isCompatible()) {
            int length = bArr.length;
            if (length < 16 || length < i) {
                throw new InvalidAlgorithmParameterException("ikm too short, must be >= " + Math.max(16, i));
            }
            if (i4 >= 0) {
                Validators.validateAesKeySize(i);
                if (i2 >= 10) {
                    if ((str2.equals("HmacSha1") && i2 > 20) || ((str2.equals("HmacSha256") && i2 > 32) || (str2.equals("HmacSha512") && i2 > 64))) {
                        throw new InvalidAlgorithmParameterException("tag size too big");
                    }
                    if ((((i3 - i4) - i2) - i) - 8 > 0) {
                        this.h = Arrays.copyOf(bArr, bArr.length);
                        this.g = str;
                        this.a = i;
                        this.b = str2;
                        this.c = i2;
                        this.d = i3;
                        this.f = i4;
                        this.e = i3 - i2;
                        return;
                    }
                    throw new InvalidAlgorithmParameterException("ciphertextSegmentSize too small");
                }
                throw new InvalidAlgorithmParameterException(b2.j(i2, "tag size too small "));
            }
            throw new InvalidAlgorithmParameterException("firstSegmentOffset must not be negative");
        }
        p5.j("Can not use AES-CTR-HMAC streaming in FIPS-mode.");
        throw null;
    }
}
