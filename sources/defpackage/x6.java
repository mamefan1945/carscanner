package defpackage;

import android.graphics.ImageDecoder;
import android.os.Build;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceDecoder;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.resource.drawable.AnimatedImageDecoder;
import com.bumptech.glide.util.ByteBufferUtil;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x6 implements ResourceDecoder {
    public final /* synthetic */ byte a;
    public final AnimatedImageDecoder b;

    public /* synthetic */ x6(AnimatedImageDecoder animatedImageDecoder, byte b) {
        this.a = b;
        this.b = animatedImageDecoder;
    }

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final Resource decode(Object obj, int i, int i2, Options options) {
        switch (this.a) {
            case 0:
                return AnimatedImageDecoder.a(ImageDecoder.createSource((ByteBuffer) obj), i, i2, options);
            default:
                return AnimatedImageDecoder.a(ImageDecoder.createSource(ByteBufferUtil.fromStream((InputStream) obj)), i, i2, options);
        }
    }

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final boolean handles(Object obj, Options options) throws IOException {
        byte b = this.a;
        AnimatedImageDecoder animatedImageDecoder = this.b;
        switch (b) {
            case 0:
                ImageHeaderParser.ImageType type = ImageHeaderParserUtils.getType(animatedImageDecoder.a, (ByteBuffer) obj);
                if (type != ImageHeaderParser.ImageType.ANIMATED_WEBP) {
                    return Build.VERSION.SDK_INT >= 31 && type == ImageHeaderParser.ImageType.ANIMATED_AVIF;
                }
                return true;
            default:
                ImageHeaderParser.ImageType type2 = ImageHeaderParserUtils.getType((List<ImageHeaderParser>) animatedImageDecoder.a, (InputStream) obj, animatedImageDecoder.b);
                if (type2 != ImageHeaderParser.ImageType.ANIMATED_WEBP) {
                    return Build.VERSION.SDK_INT >= 31 && type2 == ImageHeaderParser.ImageType.ANIMATED_AVIF;
                }
                return true;
        }
    }
}
