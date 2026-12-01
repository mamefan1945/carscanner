package defpackage;

import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.util.Base64;
import android.util.Xml;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class zb0 {
    public static final int FETCH_STRATEGY_ASYNC = 1;
    public static final int FETCH_STRATEGY_BLOCKING = 0;
    public static final int INFINITE_TIMEOUT_VALUE = -1;

    public static vb0 a(XmlResourceParser xmlResourceParser, Resources resources) {
        int next;
        int i;
        ArrayList arrayList;
        List list;
        TypedArray typedArray;
        do {
            next = xmlResourceParser.next();
            i = 2;
            if (next == 2) {
                break;
            }
        } while (next != 1);
        if (next != 2) {
            throw new XmlPullParserException("No start tag found");
        }
        vb0 vb0Var = null;
        xmlResourceParser.require(2, null, "font-family");
        if (!xmlResourceParser.getName().equals("font-family")) {
            c(xmlResourceParser);
            return null;
        }
        TypedArray typedArrayObtainAttributes = resources.obtainAttributes(Xml.asAttributeSet(xmlResourceParser), ii1.FontFamily);
        String string = typedArrayObtainAttributes.getString(ii1.FontFamily_fontProviderAuthority);
        String string2 = typedArrayObtainAttributes.getString(ii1.FontFamily_fontProviderPackage);
        String string3 = typedArrayObtainAttributes.getString(ii1.FontFamily_fontProviderQuery);
        String string4 = typedArrayObtainAttributes.getString(ii1.FontFamily_fontProviderFallbackQuery);
        int resourceId = typedArrayObtainAttributes.getResourceId(ii1.FontFamily_fontProviderCerts, 0);
        int integer = typedArrayObtainAttributes.getInteger(ii1.FontFamily_fontProviderFetchStrategy, 1);
        int integer2 = typedArrayObtainAttributes.getInteger(ii1.FontFamily_fontProviderFetchTimeout, 500);
        String string5 = typedArrayObtainAttributes.getString(ii1.FontFamily_fontProviderSystemFontFamily);
        typedArrayObtainAttributes.recycle();
        if (string == null || string2 == null) {
            ArrayList arrayList2 = new ArrayList();
            while (xmlResourceParser.next() != 3) {
                if (xmlResourceParser.getEventType() == 2) {
                    if (xmlResourceParser.getName().equals("font")) {
                        TypedArray typedArrayObtainAttributes2 = resources.obtainAttributes(Xml.asAttributeSet(xmlResourceParser), ii1.FontFamilyFont);
                        int i2 = ii1.FontFamilyFont_fontWeight;
                        if (!typedArrayObtainAttributes2.hasValue(i2)) {
                            i2 = ii1.FontFamilyFont_android_fontWeight;
                        }
                        int i3 = typedArrayObtainAttributes2.getInt(i2, 400);
                        int i4 = ii1.FontFamilyFont_fontStyle;
                        if (!typedArrayObtainAttributes2.hasValue(i4)) {
                            i4 = ii1.FontFamilyFont_android_fontStyle;
                        }
                        boolean z = 1 == typedArrayObtainAttributes2.getInt(i4, 0);
                        int i5 = ii1.FontFamilyFont_ttcIndex;
                        if (!typedArrayObtainAttributes2.hasValue(i5)) {
                            i5 = ii1.FontFamilyFont_android_ttcIndex;
                        }
                        int i6 = ii1.FontFamilyFont_fontVariationSettings;
                        if (!typedArrayObtainAttributes2.hasValue(i6)) {
                            i6 = ii1.FontFamilyFont_android_fontVariationSettings;
                        }
                        String string6 = typedArrayObtainAttributes2.getString(i6);
                        int i7 = typedArrayObtainAttributes2.getInt(i5, 0);
                        int i8 = ii1.FontFamilyFont_font;
                        if (!typedArrayObtainAttributes2.hasValue(i8)) {
                            i8 = ii1.FontFamilyFont_android_font;
                        }
                        int resourceId2 = typedArrayObtainAttributes2.getResourceId(i8, 0);
                        String string7 = typedArrayObtainAttributes2.getString(i8);
                        typedArrayObtainAttributes2.recycle();
                        while (xmlResourceParser.next() != 3) {
                            c(xmlResourceParser);
                        }
                        arrayList2.add(new xb0(string7, i3, z, string6, i7, resourceId2));
                    } else {
                        c(xmlResourceParser);
                    }
                }
            }
            if (arrayList2.isEmpty()) {
                return null;
            }
            return new wb0((xb0[]) arrayList2.toArray(new xb0[0]));
        }
        List listB = b(resources, resourceId);
        ArrayList arrayList3 = new ArrayList();
        while (xmlResourceParser.next() != 3) {
            if (xmlResourceParser.getEventType() == i) {
                if (xmlResourceParser.getName().equals("fallback")) {
                    TypedArray typedArrayObtainAttributes3 = resources.obtainAttributes(Xml.asAttributeSet(xmlResourceParser), ii1.FontFamilyProviderFallback);
                    try {
                        String string8 = typedArrayObtainAttributes3.getString(ii1.FontFamilyProviderFallback_fontProviderQuery);
                        String string9 = typedArrayObtainAttributes3.getString(ii1.FontFamilyProviderFallback_fontProviderSystemFontFamily);
                        String string10 = typedArrayObtainAttributes3.getString(ii1.FontFamilyProviderFallback_fontVariationSettings);
                        if (string8 == null) {
                            typedArray = typedArrayObtainAttributes3;
                            throw new XmlPullParserException("query attribute must be set in fallback element");
                        }
                        while (xmlResourceParser.next() != 3) {
                            c(xmlResourceParser);
                        }
                        arrayList = arrayList3;
                        list = listB;
                        typedArray = typedArrayObtainAttributes3;
                        try {
                            ob0 ob0Var = new ob0(string, string2, string8, list, string9, string10);
                            typedArray.recycle();
                            arrayList.add(ob0Var);
                        } catch (Throwable th) {
                            th = th;
                        }
                        th = th;
                    } catch (Throwable th2) {
                        th = th2;
                        typedArray = typedArrayObtainAttributes3;
                    }
                    typedArray.recycle();
                    throw th;
                }
                arrayList = arrayList3;
                list = listB;
                c(xmlResourceParser);
                string5 = string5;
                arrayList3 = arrayList;
                listB = list;
                i = 2;
                integer2 = integer2;
                vb0Var = vb0Var;
            }
        }
        vb0 vb0Var2 = vb0Var;
        ArrayList arrayList4 = arrayList3;
        int i9 = integer2;
        List list2 = listB;
        String str = string5;
        if (!arrayList4.isEmpty()) {
            return new yb0(arrayList4, integer, i9, str);
        }
        if (string3 == null) {
            jj1.h("The provider font XML requires query attribute or fallback children.");
            return vb0Var2;
        }
        arrayList4.add(new ob0(string, string2, string3, list2, null, null));
        if (string4 != null) {
            arrayList4.add(new ob0(string, string2, string4, list2, null, null));
        }
        return new yb0(arrayList4, integer, i9, str);
    }

    public static List b(Resources resources, int i) {
        if (i == 0) {
            return Collections.EMPTY_LIST;
        }
        TypedArray typedArrayObtainTypedArray = resources.obtainTypedArray(i);
        try {
            if (typedArrayObtainTypedArray.length() == 0) {
                return Collections.EMPTY_LIST;
            }
            ArrayList arrayList = new ArrayList();
            if (typedArrayObtainTypedArray.getType(0) == 1) {
                for (int i2 = 0; i2 < typedArrayObtainTypedArray.length(); i2++) {
                    int resourceId = typedArrayObtainTypedArray.getResourceId(i2, 0);
                    if (resourceId != 0) {
                        String[] stringArray = resources.getStringArray(resourceId);
                        ArrayList arrayList2 = new ArrayList();
                        for (String str : stringArray) {
                            arrayList2.add(Base64.decode(str, 0));
                        }
                        arrayList.add(arrayList2);
                    }
                }
            } else {
                String[] stringArray2 = resources.getStringArray(i);
                ArrayList arrayList3 = new ArrayList();
                for (String str2 : stringArray2) {
                    arrayList3.add(Base64.decode(str2, 0));
                }
                arrayList.add(arrayList3);
            }
            return arrayList;
        } finally {
            typedArrayObtainTypedArray.recycle();
        }
    }

    public static void c(XmlPullParser xmlPullParser) throws XmlPullParserException, IOException {
        int i = 1;
        while (i > 0) {
            int next = xmlPullParser.next();
            if (next == 2) {
                i++;
            } else if (next == 3) {
                i--;
            }
        }
    }
}
