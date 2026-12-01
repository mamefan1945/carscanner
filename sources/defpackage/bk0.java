package defpackage;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.util.ByteBufferUtil;
import java.nio.ByteBuffer;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bk0 implements fk0 {
    public final ByteBuffer a;
    public final List b;
    public final ArrayPool c;

    public bk0(List list, ByteBuffer byteBuffer, ArrayPool arrayPool) {
        this.a = byteBuffer;
        this.b = list;
        this.c = arrayPool;
    }

    @Override // defpackage.fk0
    public final int a() {
        return ImageHeaderParserUtils.getOrientation((List<ImageHeaderParser>) this.b, ByteBufferUtil.rewind(this.a), this.c);
    }

    @Override // defpackage.fk0
    public final Bitmap b(BitmapFactory.Options options) {
        return BitmapFactory.decodeStream(ByteBufferUtil.toStream(ByteBufferUtil.rewind(this.a)), null, options);
    }

    @Override // defpackage.fk0
    public final ImageHeaderParser.ImageType d() {
        return ImageHeaderParserUtils.getType(this.b, ByteBufferUtil.rewind(this.a));
    }

    @Override // defpackage.fk0
    public final void c() {
    }
}
