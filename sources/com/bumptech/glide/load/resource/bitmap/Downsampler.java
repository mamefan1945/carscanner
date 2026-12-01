package com.bumptech.glide.load.resource.bitmap;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.ColorSpace;
import android.os.Build;
import android.os.ParcelFileDescriptor;
import android.util.DisplayMetrics;
import android.util.Log;
import com.bumptech.glide.load.DecodeFormat;
import com.bumptech.glide.load.ImageHeaderParser;
import com.bumptech.glide.load.Option;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.PreferredColorSpace;
import com.bumptech.glide.load.data.ParcelFileDescriptorRewinder;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.util.LogTime;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.Util;
import defpackage.ak0;
import defpackage.bk0;
import defpackage.ck0;
import defpackage.dk0;
import defpackage.ek0;
import defpackage.fk0;
import defpackage.jj1;
import defpackage.qf;
import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.Arrays;
import java.util.Collections;
import java.util.EnumSet;
import java.util.HashSet;
import java.util.List;
import java.util.Queue;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Downsampler {
    public static final Option<Boolean> ALLOW_HARDWARE_CONFIG;
    public static final Option<Boolean> FIX_BITMAP_SIZE_TO_REQUESTED_DIMENSIONS;
    public static final Set f;
    public static final g g;
    public static final Queue h;
    public final BitmapPool a;
    public final DisplayMetrics b;
    public final ArrayPool c;
    public final List d;
    public final HardwareConfigState e = HardwareConfigState.getInstance();
    public static final Option<DecodeFormat> DECODE_FORMAT = Option.memory("com.bumptech.glide.load.resource.bitmap.Downsampler.DecodeFormat", DecodeFormat.DEFAULT);
    public static final Option<PreferredColorSpace> PREFERRED_COLOR_SPACE = Option.memory("com.bumptech.glide.load.resource.bitmap.Downsampler.PreferredColorSpace");

    @Deprecated
    public static final Option<DownsampleStrategy> DOWNSAMPLE_STRATEGY = DownsampleStrategy.OPTION;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface DecodeCallbacks {
        void a(Bitmap bitmap, BitmapPool bitmapPool);

        void b();
    }

    static {
        Boolean bool = Boolean.FALSE;
        FIX_BITMAP_SIZE_TO_REQUESTED_DIMENSIONS = Option.memory("com.bumptech.glide.load.resource.bitmap.Downsampler.FixBitmapSize", bool);
        ALLOW_HARDWARE_CONFIG = Option.memory("com.bumptech.glide.load.resource.bitmap.Downsampler.AllowHardwareDecode", bool);
        f = Collections.unmodifiableSet(new HashSet(Arrays.asList("image/vnd.wap.wbmp", "image/x-ico")));
        g = new g();
        Collections.unmodifiableSet(EnumSet.of(ImageHeaderParser.ImageType.JPEG, ImageHeaderParser.ImageType.PNG_A, ImageHeaderParser.ImageType.PNG));
        h = Util.createQueue(0);
    }

    public Downsampler(List<ImageHeaderParser> list, DisplayMetrics displayMetrics, BitmapPool bitmapPool, ArrayPool arrayPool) {
        this.d = list;
        this.b = (DisplayMetrics) Preconditions.checkNotNull(displayMetrics);
        this.a = (BitmapPool) Preconditions.checkNotNull(bitmapPool);
        this.c = (ArrayPool) Preconditions.checkNotNull(arrayPool);
    }

    /* JADX WARN: Code restructure failed: missing block: B:26:?, code lost:
    
        throw r1;
     */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public static android.graphics.Bitmap b(defpackage.fk0 r5, android.graphics.BitmapFactory.Options r6, com.bumptech.glide.load.resource.bitmap.Downsampler.DecodeCallbacks r7, com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool r8) {
        /*
            java.lang.String r0 = "Downsampler"
            boolean r1 = r6.inJustDecodeBounds
            if (r1 != 0) goto Lc
            r7.b()
            r5.c()
        Lc:
            int r1 = r6.outWidth
            int r2 = r6.outHeight
            java.lang.String r3 = r6.outMimeType
            java.util.concurrent.locks.Lock r4 = com.bumptech.glide.load.resource.bitmap.TransformationUtils.getBitmapDrawableLock()
            r4.lock()
            android.graphics.Bitmap r5 = r5.b(r6)     // Catch: java.lang.IllegalArgumentException -> L25 java.lang.Throwable -> L47
        L1d:
            java.util.concurrent.locks.Lock r6 = com.bumptech.glide.load.resource.bitmap.TransformationUtils.getBitmapDrawableLock()
            r6.unlock()
            return r5
        L25:
            r4 = move-exception
            java.io.IOException r1 = d(r4, r1, r2, r3, r6)     // Catch: java.lang.Throwable -> L47
            r2 = 3
            boolean r2 = android.util.Log.isLoggable(r0, r2)     // Catch: java.lang.Throwable -> L47
            if (r2 == 0) goto L36
            java.lang.String r2 = "Failed to decode with inBitmap, trying again without Bitmap re-use"
            android.util.Log.d(r0, r2, r1)     // Catch: java.lang.Throwable -> L47
        L36:
            android.graphics.Bitmap r0 = r6.inBitmap     // Catch: java.lang.Throwable -> L47
            if (r0 == 0) goto L46
            r8.put(r0)     // Catch: java.io.IOException -> L45 java.lang.Throwable -> L47
            r0 = 0
            r6.inBitmap = r0     // Catch: java.io.IOException -> L45 java.lang.Throwable -> L47
            android.graphics.Bitmap r5 = b(r5, r6, r7, r8)     // Catch: java.io.IOException -> L45 java.lang.Throwable -> L47
            goto L1d
        L45:
            throw r1     // Catch: java.lang.Throwable -> L47
        L46:
            throw r1     // Catch: java.lang.Throwable -> L47
        L47:
            r5 = move-exception
            java.util.concurrent.locks.Lock r6 = com.bumptech.glide.load.resource.bitmap.TransformationUtils.getBitmapDrawableLock()
            r6.unlock()
            throw r5
        */
        throw new UnsupportedOperationException("Method not decompiled: com.bumptech.glide.load.resource.bitmap.Downsampler.b(fk0, android.graphics.BitmapFactory$Options, com.bumptech.glide.load.resource.bitmap.Downsampler$DecodeCallbacks, com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool):android.graphics.Bitmap");
    }

    public static String c(Bitmap bitmap) {
        if (bitmap == null) {
            return null;
        }
        return "[" + bitmap.getWidth() + "x" + bitmap.getHeight() + "] " + bitmap.getConfig() + (" (" + bitmap.getAllocationByteCount() + ")");
    }

    public static IOException d(IllegalArgumentException illegalArgumentException, int i, int i2, String str, BitmapFactory.Options options) {
        return new IOException("Exception decoding bitmap, outWidth: " + i + ", outHeight: " + i2 + ", outMimeType: " + str + ", inBitmap: " + c(options.inBitmap), illegalArgumentException);
    }

    private Resource<Bitmap> decode(fk0 fk0Var, int i, int i2, Options options, DecodeCallbacks decodeCallbacks) {
        BitmapFactory.Options options2;
        BitmapFactory.Options options3;
        byte[] bArr = (byte[]) this.c.get(65536, byte[].class);
        synchronized (Downsampler.class) {
            Queue queue = h;
            synchronized (queue) {
                options2 = (BitmapFactory.Options) queue.poll();
            }
            if (options2 == null) {
                options2 = new BitmapFactory.Options();
                f(options2);
            }
            options3 = options2;
        }
        options3.inTempStorage = bArr;
        DecodeFormat decodeFormat = (DecodeFormat) options.get(DECODE_FORMAT);
        PreferredColorSpace preferredColorSpace = (PreferredColorSpace) options.get(PREFERRED_COLOR_SPACE);
        DownsampleStrategy downsampleStrategy = (DownsampleStrategy) options.get(DownsampleStrategy.OPTION);
        boolean zBooleanValue = ((Boolean) options.get(FIX_BITMAP_SIZE_TO_REQUESTED_DIMENSIONS)).booleanValue();
        Option<Boolean> option = ALLOW_HARDWARE_CONFIG;
        try {
            return BitmapResource.obtain(a(fk0Var, options3, downsampleStrategy, decodeFormat, preferredColorSpace, options.get(option) != null && ((Boolean) options.get(option)).booleanValue(), i, i2, zBooleanValue, decodeCallbacks), this.a);
        } finally {
            e(options3);
            this.c.put(bArr);
        }
    }

    public static void e(BitmapFactory.Options options) {
        f(options);
        Queue queue = h;
        synchronized (queue) {
            queue.offer(options);
        }
    }

    public static void f(BitmapFactory.Options options) {
        options.inTempStorage = null;
        options.inDither = false;
        options.inScaled = false;
        options.inSampleSize = 1;
        options.inPreferredConfig = null;
        options.inJustDecodeBounds = false;
        options.inDensity = 0;
        options.inTargetDensity = 0;
        if (Build.VERSION.SDK_INT >= 26) {
            options.inPreferredColorSpace = null;
            options.outColorSpace = null;
            options.outConfig = null;
        }
        options.outWidth = 0;
        options.outHeight = 0;
        options.outMimeType = null;
        options.inBitmap = null;
        options.inMutable = true;
    }

    /* JADX WARN: Code duplicated, block: B:101:0x020a  */
    /* JADX WARN: Code duplicated, block: B:103:0x027d  */
    /* JADX WARN: Code duplicated, block: B:160:0x03f8  */
    /* JADX WARN: Code duplicated, block: B:61:0x0122  */
    /* JADX WARN: Code duplicated, block: B:63:0x013d  */
    /* JADX WARN: Code duplicated, block: B:64:0x0141  */
    /* JADX WARN: Code duplicated, block: B:83:0x019a  */
    /* JADX WARN: Code duplicated, block: B:86:0x01b6  */
    /* JADX WARN: Code duplicated, block: B:87:0x01b9  */
    /* JADX WARN: Code duplicated, block: B:90:0x01e3  */
    /* JADX WARN: Code duplicated, block: B:91:0x01e6  */
    /* JADX WARN: Code duplicated, block: B:98:0x01fe  */
    public final Bitmap a(fk0 fk0Var, BitmapFactory.Options options, DownsampleStrategy downsampleStrategy, DecodeFormat decodeFormat, PreferredColorSpace preferredColorSpace, boolean z, int i, int i2, boolean z2, DecodeCallbacks decodeCallbacks) {
        int i3;
        int i4;
        int i5;
        String str;
        String str2;
        BitmapPool bitmapPool;
        int i6;
        int i7;
        int i8;
        BitmapPool bitmapPool2;
        Bitmap.Config config;
        boolean zHasAlpha;
        int i9;
        int i10;
        int i11;
        int i12;
        int iFloor;
        double dFloor;
        int iRound;
        double scaleFactor;
        double d;
        double d2;
        int i13;
        int i14;
        long logTime = LogTime.getLogTime();
        options.inJustDecodeBounds = true;
        BitmapPool bitmapPool3 = this.a;
        b(fk0Var, options, decodeCallbacks, bitmapPool3);
        options.inJustDecodeBounds = false;
        int[] iArr = {options.outWidth, options.outHeight};
        int i15 = iArr[0];
        int i16 = iArr[1];
        String str3 = options.outMimeType;
        boolean z3 = (i15 == -1 || i16 == -1) ? false : z;
        int iA = fk0Var.a();
        int exifOrientationDegrees = TransformationUtils.getExifOrientationDegrees(iA);
        boolean zIsExifOrientationRequired = TransformationUtils.isExifOrientationRequired(iA);
        if (i == Integer.MIN_VALUE) {
            if (exifOrientationDegrees != 90) {
                i3 = 270;
                if (exifOrientationDegrees != 270) {
                    i4 = i15;
                }
            } else {
                i3 = 270;
            }
            i4 = i16;
        } else {
            i3 = 270;
            i4 = i;
        }
        if (i2 == Integer.MIN_VALUE) {
            i5 = (exifOrientationDegrees == 90 || exifOrientationDegrees == i3) ? i15 : i16;
        } else {
            i5 = i2;
        }
        ImageHeaderParser.ImageType imageTypeD = fk0Var.d();
        float f2 = 1.0f;
        boolean z4 = z3;
        if (i15 <= 0 || i16 <= 0) {
            str = ", density: ";
            str2 = ", target density: ";
            bitmapPool = bitmapPool3;
            i6 = i16;
            i7 = i4;
            if (Log.isLoggable("Downsampler", 3)) {
                Log.d("Downsampler", "Unable to determine dimensions for: " + imageTypeD + " with target [" + i7 + "x" + i5 + "]");
            }
        } else {
            if (exifOrientationDegrees == 90 || exifOrientationDegrees == 270) {
                i9 = i16;
                i10 = i15;
            } else {
                i10 = i16;
                i9 = i15;
            }
            i7 = i4;
            float scaleFactor2 = downsampleStrategy.getScaleFactor(i9, i10, i7, i5);
            if (scaleFactor2 <= qf.HUE_RED) {
                throw new IllegalArgumentException("Cannot scale with factor: " + scaleFactor2 + " from: " + downsampleStrategy + ", source: [" + i15 + "x" + i16 + "], target: [" + i7 + "x" + i5 + "]");
            }
            DownsampleStrategy.SampleSizeRounding sampleSizeRounding = downsampleStrategy.getSampleSizeRounding(i9, i10, i7, i5);
            if (sampleSizeRounding == null) {
                jj1.h("Cannot round with null rounding");
                return null;
            }
            float f3 = i9;
            int i17 = i9;
            float f4 = i10;
            int i18 = i10;
            int i19 = (int) (((double) (scaleFactor2 * f4)) + 0.5d);
            int i20 = i17 / ((int) (((double) (scaleFactor2 * f3)) + 0.5d));
            int i21 = i18 / i19;
            DownsampleStrategy.SampleSizeRounding sampleSizeRounding2 = DownsampleStrategy.SampleSizeRounding.MEMORY;
            int iMax = sampleSizeRounding == sampleSizeRounding2 ? Math.max(i20, i21) : Math.min(i20, i21);
            int i22 = Build.VERSION.SDK_INT;
            int i23 = iMax;
            if (i22 <= 23) {
                i11 = i16;
                if (f.contains(options.outMimeType)) {
                    i12 = 1;
                }
                options.inSampleSize = i12;
                if (imageTypeD == ImageHeaderParser.ImageType.JPEG) {
                    float fMin = Math.min(i12, 8);
                    iFloor = (int) Math.ceil(f3 / fMin);
                    iRound = (int) Math.ceil(f4 / fMin);
                    i14 = i12 / 8;
                    if (i14 > 0) {
                        iFloor /= i14;
                        iRound /= i14;
                    }
                } else {
                    if (imageTypeD != ImageHeaderParser.ImageType.PNG || imageTypeD == ImageHeaderParser.ImageType.PNG_A) {
                        float f5 = i12;
                        iFloor = (int) Math.floor(f3 / f5);
                        dFloor = Math.floor(f4 / f5);
                    } else if (imageTypeD.isWebp()) {
                        if (i22 >= 24) {
                            float f6 = i12;
                            iFloor = Math.round(f3 / f6);
                            iRound = Math.round(f4 / f6);
                        } else {
                            float f7 = i12;
                            iFloor = (int) Math.floor(f3 / f7);
                            dFloor = Math.floor(f4 / f7);
                        }
                    } else if (i17 % i12 == 0 && i18 % i12 == 0) {
                        iFloor = i17 / i12;
                        iRound = i18 / i12;
                    } else {
                        options.inJustDecodeBounds = true;
                        b(fk0Var, options, decodeCallbacks, bitmapPool3);
                        options.inJustDecodeBounds = false;
                        int[] iArr2 = {options.outWidth, options.outHeight};
                        int i24 = iArr2[0];
                        iRound = iArr2[1];
                        iFloor = i24;
                    }
                    iRound = (int) dFloor;
                }
                scaleFactor = downsampleStrategy.getScaleFactor(iFloor, iRound, i7, i5);
                if (scaleFactor <= 1.0d) {
                    d = scaleFactor;
                } else {
                    d = 1.0d / scaleFactor;
                }
                bitmapPool = bitmapPool3;
                int iRound2 = (int) Math.round(d * 2.147483647E9d);
                int i25 = (int) ((((double) iRound2) * scaleFactor) + 0.5d);
                options.inTargetDensity = (int) (((scaleFactor / ((double) (i25 / iRound2))) * ((double) i25)) + 0.5d);
                if (scaleFactor <= 1.0d) {
                    d2 = scaleFactor;
                } else {
                    d2 = 1.0d / scaleFactor;
                }
                int iRound3 = (int) Math.round(d2 * 2.147483647E9d);
                options.inDensity = iRound3;
                i13 = options.inTargetDensity;
                if (i13 > 0 || iRound3 <= 0 || i13 == iRound3) {
                    options.inTargetDensity = 0;
                    options.inDensity = 0;
                } else {
                    options.inScaled = true;
                }
                if (Log.isLoggable("Downsampler", 2)) {
                    StringBuilder sb = new StringBuilder("Calculate scaling, source: [");
                    sb.append(i15);
                    sb.append("x");
                    i6 = i11;
                    sb.append(i6);
                    sb.append("], degreesToRotate: ");
                    sb.append(exifOrientationDegrees);
                    sb.append(", target: [");
                    sb.append(i7);
                    sb.append("x");
                    sb.append(i5);
                    sb.append("], power of two scaled: [");
                    sb.append(iFloor);
                    sb.append("x");
                    sb.append(iRound);
                    sb.append("], exact scale factor: ");
                    sb.append(scaleFactor2);
                    sb.append(", power of 2 sample size: ");
                    sb.append(i12);
                    sb.append(", adjusted scale factor: ");
                    sb.append(scaleFactor);
                    str2 = ", target density: ";
                    sb.append(str2);
                    sb.append(options.inTargetDensity);
                    str = ", density: ";
                    sb.append(str);
                    sb.append(options.inDensity);
                    Log.v("Downsampler", sb.toString());
                } else {
                    str = r6;
                    str2 = ", target density: ";
                    i6 = i11;
                }
            } else {
                i11 = i16;
            }
            int iMax2 = Math.max(1, Integer.highestOneBit(i23));
            if (sampleSizeRounding == sampleSizeRounding2 && iMax2 < 1.0f / scaleFactor2) {
                iMax2 <<= 1;
            }
            i12 = iMax2;
            options.inSampleSize = i12;
            if (imageTypeD == ImageHeaderParser.ImageType.JPEG) {
                float fMin2 = Math.min(i12, 8);
                iFloor = (int) Math.ceil(f3 / fMin2);
                iRound = (int) Math.ceil(f4 / fMin2);
                i14 = i12 / 8;
                if (i14 > 0) {
                    iFloor /= i14;
                    iRound /= i14;
                }
            } else if (imageTypeD != ImageHeaderParser.ImageType.PNG) {
                float f8 = i12;
                iFloor = (int) Math.floor(f3 / f8);
                dFloor = Math.floor(f4 / f8);
                iRound = (int) dFloor;
            } else {
                float f9 = i12;
                iFloor = (int) Math.floor(f3 / f9);
                dFloor = Math.floor(f4 / f9);
                iRound = (int) dFloor;
            }
            scaleFactor = downsampleStrategy.getScaleFactor(iFloor, iRound, i7, i5);
            if (scaleFactor <= 1.0d) {
                d = scaleFactor;
            } else {
                d = 1.0d / scaleFactor;
            }
            bitmapPool = bitmapPool3;
            int iRound4 = (int) Math.round(d * 2.147483647E9d);
            int i26 = (int) ((((double) iRound4) * scaleFactor) + 0.5d);
            options.inTargetDensity = (int) (((scaleFactor / ((double) (i26 / iRound4))) * ((double) i26)) + 0.5d);
            if (scaleFactor <= 1.0d) {
                d2 = scaleFactor;
            } else {
                d2 = 1.0d / scaleFactor;
            }
            int iRound5 = (int) Math.round(d2 * 2.147483647E9d);
            options.inDensity = iRound5;
            i13 = options.inTargetDensity;
            if (i13 > 0) {
                options.inTargetDensity = 0;
                options.inDensity = 0;
            } else {
                options.inTargetDensity = 0;
                options.inDensity = 0;
            }
            if (Log.isLoggable("Downsampler", 2)) {
                StringBuilder sb2 = new StringBuilder("Calculate scaling, source: [");
                sb2.append(i15);
                sb2.append("x");
                i6 = i11;
                sb2.append(i6);
                sb2.append("], degreesToRotate: ");
                sb2.append(exifOrientationDegrees);
                sb2.append(", target: [");
                sb2.append(i7);
                sb2.append("x");
                sb2.append(i5);
                sb2.append("], power of two scaled: [");
                sb2.append(iFloor);
                sb2.append("x");
                sb2.append(iRound);
                sb2.append("], exact scale factor: ");
                sb2.append(scaleFactor2);
                sb2.append(", power of 2 sample size: ");
                sb2.append(i12);
                sb2.append(", adjusted scale factor: ");
                sb2.append(scaleFactor);
                str2 = ", target density: ";
                sb2.append(str2);
                sb2.append(options.inTargetDensity);
                str = ", density: ";
                sb2.append(str);
                sb2.append(options.inDensity);
                Log.v("Downsampler", sb2.toString());
            } else {
                str = r6;
                str2 = ", target density: ";
                i6 = i11;
            }
        }
        boolean zIsHardwareConfigAllowed = this.e.isHardwareConfigAllowed(i7, i5, z4, zIsExifOrientationRequired);
        if (zIsHardwareConfigAllowed) {
            options.inPreferredConfig = Bitmap.Config.HARDWARE;
            options.inMutable = false;
        }
        if (!zIsHardwareConfigAllowed) {
            if (decodeFormat != DecodeFormat.PREFER_ARGB_8888) {
                try {
                    zHasAlpha = fk0Var.d().hasAlpha();
                } catch (IOException e) {
                    if (Log.isLoggable("Downsampler", 3)) {
                        Log.d("Downsampler", "Cannot determine whether the image has alpha or not from header, format " + decodeFormat, e);
                    }
                    zHasAlpha = false;
                }
                Bitmap.Config config2 = zHasAlpha ? Bitmap.Config.ARGB_8888 : Bitmap.Config.RGB_565;
                options.inPreferredConfig = config2;
                if (config2 == Bitmap.Config.RGB_565) {
                    options.inDither = true;
                }
            } else {
                options.inPreferredConfig = Bitmap.Config.ARGB_8888;
            }
        }
        if (i15 < 0 || i6 < 0 || !z2) {
            int i27 = options.inTargetDensity;
            if (i27 > 0 && (i8 = options.inDensity) > 0 && i27 != i8) {
                f2 = i27 / i8;
            }
            float f10 = f2;
            int i28 = options.inSampleSize;
            float f11 = i28;
            int iCeil = (int) Math.ceil(i15 / f11);
            int iCeil2 = (int) Math.ceil(i6 / f11);
            int iRound6 = Math.round(iCeil * f10);
            int iRound7 = Math.round(iCeil2 * f10);
            if (Log.isLoggable("Downsampler", 2)) {
                Log.v("Downsampler", "Calculated target [" + iRound6 + "x" + iRound7 + "] for source [" + i15 + "x" + i6 + "], sampleSize: " + i28 + ", targetDensity: " + options.inTargetDensity + str + options.inDensity + ", density multiplier: " + f10);
            }
            i7 = iRound6;
            i5 = iRound7;
        }
        if (i7 <= 0 || i5 <= 0) {
            bitmapPool2 = bitmapPool;
        } else {
            if (Build.VERSION.SDK_INT < 26) {
                config = null;
            } else if (options.inPreferredConfig == Bitmap.Config.HARDWARE) {
                bitmapPool2 = bitmapPool;
            } else {
                config = options.outConfig;
            }
            if (config == null) {
                config = options.inPreferredConfig;
            }
            bitmapPool2 = bitmapPool;
            options.inBitmap = bitmapPool2.getDirty(i7, i5, config);
        }
        if (preferredColorSpace != null) {
            int i29 = Build.VERSION.SDK_INT;
            if (i29 >= 28) {
                options.inPreferredColorSpace = ColorSpace.get((preferredColorSpace == PreferredColorSpace.DISPLAY_P3 && options.outColorSpace != null && options.outColorSpace.isWideGamut()) ? ColorSpace.Named.DISPLAY_P3 : ColorSpace.Named.SRGB);
            } else if (i29 >= 26) {
                ColorSpace.Named unused = ColorSpace.Named.SRGB;
                options.inPreferredColorSpace = ColorSpace.get(ColorSpace.Named.SRGB);
            }
        }
        Bitmap bitmapB = b(fk0Var, options, decodeCallbacks, bitmapPool2);
        decodeCallbacks.a(bitmapB, bitmapPool2);
        if (Log.isLoggable("Downsampler", 2)) {
            Log.v("Downsampler", "Decoded " + c(bitmapB) + " from [" + i15 + "x" + i6 + "] " + str3 + " with inBitmap " + c(options.inBitmap) + " for [" + i + "x" + i2 + "], sample size: " + options.inSampleSize + str + options.inDensity + str2 + options.inTargetDensity + ", thread: " + Thread.currentThread().getName() + ", duration: " + LogTime.getElapsedMillis(logTime));
        }
        if (bitmapB == null) {
            return null;
        }
        bitmapB.setDensity(this.b.densityDpi);
        Bitmap bitmapRotateImageExif = TransformationUtils.rotateImageExif(bitmapPool2, bitmapB, iA);
        if (!bitmapB.equals(bitmapRotateImageExif)) {
            bitmapPool2.put(bitmapB);
        }
        return bitmapRotateImageExif;
    }

    public boolean handles(ParcelFileDescriptor parcelFileDescriptor) {
        return ParcelFileDescriptorRewinder.isSupported();
    }

    public boolean handles(ByteBuffer byteBuffer) {
        return true;
    }

    public boolean handles(InputStream inputStream) {
        return true;
    }

    public Resource<Bitmap> decode(ByteBuffer byteBuffer, int i, int i2, Options options) {
        return decode(new bk0(this.d, byteBuffer, this.c), i, i2, options, g);
    }

    public Resource<Bitmap> decode(InputStream inputStream, int i, int i2, Options options, DecodeCallbacks decodeCallbacks) {
        return decode(new dk0(this.d, inputStream, this.c), i, i2, options, decodeCallbacks);
    }

    public void decode(byte[] bArr, int i, int i2, Options options) {
        decode(new ak0(bArr, this.d, this.c), i, i2, options, g);
    }

    public void decode(File file, int i, int i2, Options options) {
        decode(new ck0(file, this.d, this.c), i, i2, options, g);
    }

    public Resource<Bitmap> decode(ParcelFileDescriptor parcelFileDescriptor, int i, int i2, Options options) {
        return decode(new ek0(parcelFileDescriptor, this.d, this.c), i, i2, options, g);
    }

    public Resource<Bitmap> decode(InputStream inputStream, int i, int i2, Options options) {
        return decode(inputStream, i, i2, options, g);
    }
}
