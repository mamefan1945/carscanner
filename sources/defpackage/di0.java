package defpackage;

import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.Enums;
import com.google.crypto.tink.subtle.prf.HkdfStreamingPrf;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.util.Arrays;
import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class di0 extends InputStream {
    public final byte[] a;
    public Mac b;
    public byte[] c;
    public ByteBuffer d;
    public int e = -1;
    public final /* synthetic */ HkdfStreamingPrf f;

    public di0(HkdfStreamingPrf hkdfStreamingPrf, byte[] bArr) {
        this.f = hkdfStreamingPrf;
        this.a = Arrays.copyOf(bArr, bArr.length);
    }

    public final void a() throws InvalidKeyException, IOException {
        HkdfStreamingPrf hkdfStreamingPrf = this.f;
        byte[] bArr = hkdfStreamingPrf.c;
        Enums.HashType hashType = hkdfStreamingPrf.a;
        try {
            Mac engineFactory = EngineFactory.MAC.getInstance(HkdfStreamingPrf.a(hashType));
            this.b = engineFactory;
            if (bArr == null || bArr.length == 0) {
                engineFactory.init(new SecretKeySpec(new byte[this.b.getMacLength()], HkdfStreamingPrf.a(hashType)));
            } else {
                engineFactory.init(new SecretKeySpec(bArr, HkdfStreamingPrf.a(hashType)));
            }
            this.b.update(hkdfStreamingPrf.b);
            this.c = this.b.doFinal();
            ByteBuffer byteBufferAllocate = ByteBuffer.allocate(0);
            this.d = byteBufferAllocate;
            byteBufferAllocate.mark();
            this.e = 0;
        } catch (GeneralSecurityException e) {
            throw new IOException("Creating HMac failed", e);
        }
    }

    public final void c() throws InvalidKeyException {
        this.b.init(new SecretKeySpec(this.c, HkdfStreamingPrf.a(this.f.a)));
        this.d.reset();
        this.b.update(this.d);
        this.b.update(this.a);
        int i = this.e + 1;
        this.e = i;
        this.b.update((byte) i);
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(this.b.doFinal());
        this.d = byteBufferWrap;
        byteBufferWrap.mark();
    }

    @Override // java.io.InputStream
    public final int read(byte[] bArr, int i, int i2) throws IOException {
        try {
            if (this.e == -1) {
                a();
            }
            int i3 = 0;
            while (i3 < i2) {
                if (!this.d.hasRemaining()) {
                    if (this.e == 255) {
                        break;
                    }
                    c();
                }
                int iMin = Math.min(i2 - i3, this.d.remaining());
                this.d.get(bArr, i, iMin);
                i += iMin;
                i3 += iMin;
            }
            return i3;
        } catch (GeneralSecurityException e) {
            this.b = null;
            throw new IOException("HkdfInputStream failed", e);
        }
    }

    @Override // java.io.InputStream
    public final int read(byte[] bArr) {
        return read(bArr, 0, bArr.length);
    }

    @Override // java.io.InputStream
    public final int read() throws IOException {
        byte[] bArr = new byte[1];
        int i = read(bArr, 0, 1);
        if (i == 1) {
            return bArr[0] & r72.MAX_VALUE;
        }
        if (i == -1) {
            return i;
        }
        gi0.l("Reading failed");
        return 0;
    }
}
