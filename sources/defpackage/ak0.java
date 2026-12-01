package defpackage;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import java.nio.ByteBuffer;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ak0 implements fk0 {
    public final byte[] a;
    public final List b;
    public final ArrayPool c;

    public ak0(byte[] bArr, List list, ArrayPool arrayPool) {
        this.a = bArr;
        this.b = list;
        this.c = arrayPool;
    }

    @Override // defpackage.fk0
    public final int a() {
        return ImageHeaderParserUtils.getOrientation((List<ImageHeaderParser>) this.b, ByteBuffer.wrap(this.a), this.c);
    }

    @Override // defpackage.fk0
    public final Bitmap b(BitmapFactory.Options options) {
        byte[] bArr = this.a;
        return BitmapFactory.decodeByteArray(bArr, 0, bArr.length, options);
    }

    @Override // defpackage.fk0
    public final ImageHeaderParser.ImageType d() {
        return ImageHeaderParserUtils.getType(this.b, ByteBuffer.wrap(this.a));
    }

    @Override // defpackage.fk0
    public final void c() {
    }
}
