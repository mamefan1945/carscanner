package com.bumptech.glide.load.resource.drawable;

import android.graphics.ImageDecoder;
import android.graphics.drawable.Drawable;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceDecoder;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.load.resource.DefaultOnHeaderDecodedListener;
import defpackage.g7;
import defpackage.my1;
import defpackage.r0;
import defpackage.w6;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class AnimatedWebpDecoder {
    public final List a;
    public final ArrayPool b;

    public AnimatedWebpDecoder(List list, ArrayPool arrayPool) {
        this.a = list;
        this.b = arrayPool;
    }

    public static w6 a(ImageDecoder.Source source, int i, int i2, Options options) throws IOException {
        Drawable drawableDecodeDrawable = ImageDecoder.decodeDrawable(source, new DefaultOnHeaderDecodedListener(i, i2, options));
        if (r0.s(drawableDecodeDrawable)) {
            return new w6(r0.f(drawableDecodeDrawable), (byte) 1);
        }
        my1.p(drawableDecodeDrawable, "Received unexpected drawable type for animated webp, failing: ");
        return null;
    }

    public static ResourceDecoder<ByteBuffer, Drawable> byteBufferDecoder(List<ImageHeaderParser> list, ArrayPool arrayPool) {
        return new g7(new AnimatedWebpDecoder(list, arrayPool), (byte) 0);
    }

    public static ResourceDecoder<InputStream, Drawable> streamDecoder(List<ImageHeaderParser> list, ArrayPool arrayPool) {
        return new g7(new AnimatedWebpDecoder(list, arrayPool), (byte) 1);
    }
}
