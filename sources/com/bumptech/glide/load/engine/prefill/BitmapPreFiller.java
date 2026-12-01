package com.bumptech.glide.load.engine.prefill;

import android.graphics.Bitmap;
import com.bumptech.glide.load.DecodeFormat;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.load.engine.cache.MemoryCache;
import com.bumptech.glide.util.Util;
import defpackage.l50;
import defpackage.sf;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class BitmapPreFiller {
    public final MemoryCache a;
    public final BitmapPool b;
    public final DecodeFormat c;
    public sf d;

    public BitmapPreFiller(MemoryCache memoryCache, BitmapPool bitmapPool, DecodeFormat decodeFormat) {
        this.a = memoryCache;
        this.b = bitmapPool;
        this.c = decodeFormat;
    }

    public void preFill(PreFillType.Builder... builderArr) {
        sf sfVar = this.d;
        if (sfVar != null) {
            sfVar.g = true;
        }
        int length = builderArr.length;
        PreFillType[] preFillTypeArr = new PreFillType[length];
        for (int i = 0; i < builderArr.length; i++) {
            PreFillType.Builder builder = builderArr[i];
            if (builder.c == null) {
                builder.setConfig(this.c == DecodeFormat.PREFER_ARGB_8888 ? Bitmap.Config.ARGB_8888 : Bitmap.Config.RGB_565);
            }
            preFillTypeArr[i] = new PreFillType(builder.a, builder.b, builder.c, builder.d);
        }
        MemoryCache memoryCache = this.a;
        long maxSize = memoryCache.getMaxSize() - memoryCache.getCurrentSize();
        BitmapPool bitmapPool = this.b;
        long maxSize2 = bitmapPool.getMaxSize() + maxSize;
        int i2 = 0;
        for (int i3 = 0; i3 < length; i3++) {
            i2 += preFillTypeArr[i3].d;
        }
        float f = maxSize2 / i2;
        HashMap map = new HashMap();
        for (int i4 = 0; i4 < length; i4++) {
            PreFillType preFillType = preFillTypeArr[i4];
            map.put(preFillType, Integer.valueOf(Math.round(preFillType.d * f) / Util.getBitmapByteSize(preFillType.a, preFillType.b, preFillType.c)));
        }
        sf sfVar2 = new sf(bitmapPool, memoryCache, new l50(map));
        this.d = sfVar2;
        Util.postOnUiThread(sfVar2);
    }
}
