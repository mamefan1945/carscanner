package androidx.emoji2.text;

import android.content.res.AssetManager;
import android.graphics.Typeface;
import android.os.Trace;
import androidx.emoji2.text.flatbuffer.MetadataList;
import defpackage.c42;
import defpackage.nc1;
import defpackage.o01;
import defpackage.p01;
import defpackage.xw;
import java.io.InputStream;
import java.lang.reflect.Method;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MetadataRepo {
    public final MetadataList a;
    public final char[] b;
    public final p01 c = new p01(1024);
    public final Typeface d;

    public MetadataRepo(Typeface typeface, MetadataList metadataList) {
        this.d = typeface;
        this.a = metadataList;
        this.b = new char[metadataList.listLength() * 2];
        int iListLength = metadataList.listLength();
        for (int i = 0; i < iListLength; i++) {
            TypefaceEmojiRasterizer typefaceEmojiRasterizer = new TypefaceEmojiRasterizer(this, i);
            Character.toChars(typefaceEmojiRasterizer.getId(), this.b, i * 2);
            nc1.a(typefaceEmojiRasterizer.getCodepointsLength() > 0, "invalid metadata codepoint length");
            this.c.a(typefaceEmojiRasterizer, 0, typefaceEmojiRasterizer.getCodepointsLength() - 1);
        }
    }

    public static MetadataRepo create(AssetManager assetManager, String str) {
        try {
            Method method = c42.b;
            Trace.beginSection("EmojiCompat.MetadataRepo.create");
            Typeface typefaceCreateFromAsset = Typeface.createFromAsset(assetManager, str);
            InputStream inputStreamOpen = assetManager.open(str);
            try {
                MetadataList metadataListB = o01.b(inputStreamOpen);
                inputStreamOpen.close();
                MetadataRepo metadataRepo = new MetadataRepo(typefaceCreateFromAsset, metadataListB);
                Trace.endSection();
                return metadataRepo;
            } catch (Throwable th) {
                if (inputStreamOpen != null) {
                    try {
                        inputStreamOpen.close();
                    } catch (Throwable th2) {
                        th.addSuppressed(th2);
                    }
                }
                throw th;
            }
        } catch (Throwable th3) {
            Method method2 = c42.b;
            Trace.endSection();
            throw th3;
        }
    }

    public char[] getEmojiCharArray() {
        return this.b;
    }

    public MetadataList getMetadataList() {
        return this.a;
    }

    public static MetadataRepo create(Typeface typeface, InputStream inputStream) {
        try {
            Method method = c42.b;
            Trace.beginSection("EmojiCompat.MetadataRepo.create");
            return new MetadataRepo(typeface, o01.b(inputStream));
        } finally {
            Method method2 = c42.b;
            Trace.endSection();
        }
    }

    public static MetadataRepo create(Typeface typeface, ByteBuffer byteBuffer) {
        try {
            Method method = c42.b;
            Trace.beginSection("EmojiCompat.MetadataRepo.create");
            ByteBuffer byteBufferDuplicate = byteBuffer.duplicate();
            byteBufferDuplicate.position((int) o01.a(new xw(byteBufferDuplicate, (byte) 1)).a);
            return new MetadataRepo(typeface, MetadataList.getRootAsMetadataList(byteBufferDuplicate));
        } finally {
            Method method2 = c42.b;
            Trace.endSection();
        }
    }

    public static MetadataRepo create(Typeface typeface) {
        try {
            Method method = c42.b;
            Trace.beginSection("EmojiCompat.MetadataRepo.create");
            return new MetadataRepo(typeface, new MetadataList());
        } finally {
            Method method2 = c42.b;
            Trace.endSection();
        }
    }
}
