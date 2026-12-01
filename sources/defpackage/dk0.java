package defpackage;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.data.InputStreamRewinder;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.util.Preconditions;
import java.io.InputStream;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dk0 implements fk0 {
    public final InputStreamRewinder a;
    public final ArrayPool b;
    public final List c;

    public dk0(List list, InputStream inputStream, ArrayPool arrayPool) {
        this.b = (ArrayPool) Preconditions.checkNotNull(arrayPool);
        this.c = (List) Preconditions.checkNotNull(list);
        this.a = new InputStreamRewinder(inputStream, arrayPool);
    }

    @Override // defpackage.fk0
    public final int a() {
        return ImageHeaderParserUtils.getOrientation((List<ImageHeaderParser>) this.c, this.a.rewindAndGet(), this.b);
    }

    @Override // defpackage.fk0
    public final Bitmap b(BitmapFactory.Options options) {
        return BitmapFactory.decodeStream(this.a.rewindAndGet(), null, options);
    }

    @Override // defpackage.fk0
    public final void c() {
        this.a.fixMarkLimits();
    }

    @Override // defpackage.fk0
    public final ImageHeaderParser.ImageType d() {
        return ImageHeaderParserUtils.getType((List<ImageHeaderParser>) this.c, this.a.rewindAndGet(), this.b);
    }
}
