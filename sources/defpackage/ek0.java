package defpackage;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.ParcelFileDescriptor;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.data.ParcelFileDescriptorRewinder;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.util.Preconditions;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ek0 implements fk0 {
    public final ArrayPool a;
    public final List b;
    public final ParcelFileDescriptorRewinder c;

    public ek0(ParcelFileDescriptor parcelFileDescriptor, List list, ArrayPool arrayPool) {
        this.a = (ArrayPool) Preconditions.checkNotNull(arrayPool);
        this.b = (List) Preconditions.checkNotNull(list);
        this.c = new ParcelFileDescriptorRewinder(parcelFileDescriptor);
    }

    @Override // defpackage.fk0
    public final int a() {
        return ImageHeaderParserUtils.getOrientation((List<ImageHeaderParser>) this.b, this.c, this.a);
    }

    @Override // defpackage.fk0
    public final Bitmap b(BitmapFactory.Options options) {
        return BitmapFactory.decodeFileDescriptor(this.c.rewindAndGet().getFileDescriptor(), null, options);
    }

    @Override // defpackage.fk0
    public final ImageHeaderParser.ImageType d() {
        return ImageHeaderParserUtils.getType((List<ImageHeaderParser>) this.b, this.c, this.a);
    }

    @Override // defpackage.fk0
    public final void c() {
    }
}
