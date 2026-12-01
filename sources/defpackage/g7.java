package defpackage;

import android.graphics.ImageDecoder;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.ImageHeaderParserUtils;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceDecoder;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.resource.drawable.AnimatedWebpDecoder;
import com.bumptech.glide.util.ByteBufferUtil;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g7 implements ResourceDecoder {
    public final /* synthetic */ byte a;
    public final AnimatedWebpDecoder b;

    public /* synthetic */ g7(AnimatedWebpDecoder animatedWebpDecoder, byte b) {
        this.a = b;
        this.b = animatedWebpDecoder;
    }

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final Resource decode(Object obj, int i, int i2, Options options) {
        switch (this.a) {
            case 0:
                return AnimatedWebpDecoder.a(ImageDecoder.createSource((ByteBuffer) obj), i, i2, options);
            default:
                return AnimatedWebpDecoder.a(ImageDecoder.createSource(ByteBufferUtil.fromStream((InputStream) obj)), i, i2, options);
        }
    }

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final boolean handles(Object obj, Options options) {
        byte b = this.a;
        AnimatedWebpDecoder animatedWebpDecoder = this.b;
        switch (b) {
            case 0:
                return ImageHeaderParserUtils.getType(animatedWebpDecoder.a, (ByteBuffer) obj) == ImageHeaderParser.ImageType.ANIMATED_WEBP;
            default:
                return ImageHeaderParserUtils.getType((List<ImageHeaderParser>) animatedWebpDecoder.a, (InputStream) obj, animatedWebpDecoder.b) == ImageHeaderParser.ImageType.ANIMATED_WEBP;
        }
    }
}
