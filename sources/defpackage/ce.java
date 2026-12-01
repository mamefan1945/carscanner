package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.os.Build;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.util.Xml;
import com.google.android.material.badge.BadgeDrawable;
import java.io.IOException;
import java.util.Locale;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ce {
    public final be a;
    public final be b;
    public final float c;
    public final float d;
    public final float e;
    public final float f;
    public final float g;
    public final float h;
    public final int i;
    public final int j;
    public final int k;

    public ce(Context context, int i, be beVar) {
        AttributeSet attributeSet;
        int styleAttribute;
        Locale locale;
        int next;
        int i2 = BadgeDrawable.o;
        int i3 = BadgeDrawable.n;
        this.b = new be();
        beVar = beVar == null ? new be() : beVar;
        if (i != 0) {
            beVar.a = i;
        }
        int i4 = beVar.a;
        if (i4 != 0) {
            try {
                XmlResourceParser xml = context.getResources().getXml(i4);
                do {
                    next = xml.next();
                    if (next == 2) {
                        break;
                    }
                } while (next != 1);
                if (next != 2) {
                    throw new XmlPullParserException("No start tag found");
                }
                if (!TextUtils.equals(xml.getName(), "badge")) {
                    throw new XmlPullParserException("Must have a <" + ((Object) "badge") + "> start tag");
                }
                AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xml);
                attributeSet = attributeSetAsAttributeSet;
                styleAttribute = attributeSetAsAttributeSet.getStyleAttribute();
            } catch (IOException | XmlPullParserException e) {
                Resources.NotFoundException notFoundException = new Resources.NotFoundException("Can't load badge resource ID #0x" + Integer.toHexString(i4));
                notFoundException.initCause(e);
                throw notFoundException;
            }
        } else {
            attributeSet = null;
            styleAttribute = 0;
        }
        TypedArray typedArrayD = y12.d(context, attributeSet, di1.Badge, i2, styleAttribute == 0 ? i3 : styleAttribute, new int[0]);
        Resources resources = context.getResources();
        this.c = typedArrayD.getDimensionPixelSize(di1.Badge_badgeRadius, -1);
        this.i = context.getResources().getDimensionPixelSize(ag1.mtrl_badge_horizontal_edge_offset);
        this.j = context.getResources().getDimensionPixelSize(ag1.mtrl_badge_text_horizontal_edge_offset);
        this.d = typedArrayD.getDimensionPixelSize(di1.Badge_badgeWithTextRadius, -1);
        int i5 = di1.Badge_badgeWidth;
        int i6 = ag1.m3_badge_size;
        this.e = typedArrayD.getDimension(i5, resources.getDimension(i6));
        int i7 = di1.Badge_badgeWithTextWidth;
        int i8 = ag1.m3_badge_with_text_size;
        this.g = typedArrayD.getDimension(i7, resources.getDimension(i8));
        this.f = typedArrayD.getDimension(di1.Badge_badgeHeight, resources.getDimension(i6));
        this.h = typedArrayD.getDimension(di1.Badge_badgeWithTextHeight, resources.getDimension(i8));
        this.k = typedArrayD.getInt(di1.Badge_offsetAlignmentMode, 1);
        be beVar2 = this.b;
        int i9 = beVar.i;
        beVar2.i = i9 == -2 ? p11.ACTION_MASK : i9;
        int i10 = beVar.k;
        if (i10 != -2) {
            beVar2.k = i10;
        } else {
            int i11 = di1.Badge_number;
            boolean zHasValue = typedArrayD.hasValue(i11);
            be beVar3 = this.b;
            if (zHasValue) {
                beVar3.k = typedArrayD.getInt(i11, 0);
            } else {
                beVar3.k = -1;
            }
        }
        String str = beVar.j;
        if (str != null) {
            this.b.j = str;
        } else {
            int i12 = di1.Badge_badgeText;
            if (typedArrayD.hasValue(i12)) {
                this.b.j = typedArrayD.getString(i12);
            }
        }
        be beVar4 = this.b;
        beVar4.o = beVar.o;
        CharSequence charSequence = beVar.p;
        beVar4.p = charSequence == null ? context.getString(qh1.mtrl_badge_numberless_content_description) : charSequence;
        be beVar5 = this.b;
        int i13 = beVar.q;
        beVar5.q = i13 == 0 ? jh1.mtrl_badge_content_description : i13;
        int i14 = beVar.r;
        beVar5.r = i14 == 0 ? qh1.mtrl_exceed_max_badge_number_content_description : i14;
        Boolean bool = beVar.t;
        beVar5.t = Boolean.valueOf(bool == null || bool.booleanValue());
        be beVar6 = this.b;
        int i15 = beVar.l;
        beVar6.l = i15 == -2 ? typedArrayD.getInt(di1.Badge_maxCharacterCount, -2) : i15;
        be beVar7 = this.b;
        int i16 = beVar.m;
        beVar7.m = i16 == -2 ? typedArrayD.getInt(di1.Badge_maxNumber, -2) : i16;
        be beVar8 = this.b;
        Integer num = beVar.e;
        beVar8.e = Integer.valueOf(num == null ? typedArrayD.getResourceId(di1.Badge_badgeShapeAppearance, uh1.ShapeAppearance_M3_Sys_Shape_Corner_Full) : num.intValue());
        be beVar9 = this.b;
        Integer num2 = beVar.f;
        beVar9.f = Integer.valueOf(num2 == null ? typedArrayD.getResourceId(di1.Badge_badgeShapeAppearanceOverlay, 0) : num2.intValue());
        be beVar10 = this.b;
        Integer num3 = beVar.g;
        beVar10.g = Integer.valueOf(num3 == null ? typedArrayD.getResourceId(di1.Badge_badgeWithTextShapeAppearance, uh1.ShapeAppearance_M3_Sys_Shape_Corner_Full) : num3.intValue());
        be beVar11 = this.b;
        Integer num4 = beVar.h;
        beVar11.h = Integer.valueOf(num4 == null ? typedArrayD.getResourceId(di1.Badge_badgeWithTextShapeAppearanceOverlay, 0) : num4.intValue());
        be beVar12 = this.b;
        Integer num5 = beVar.b;
        beVar12.b = Integer.valueOf(num5 == null ? nx0.b(context, typedArrayD, di1.Badge_backgroundColor).getDefaultColor() : num5.intValue());
        be beVar13 = this.b;
        Integer num6 = beVar.d;
        beVar13.d = Integer.valueOf(num6 == null ? typedArrayD.getResourceId(di1.Badge_badgeTextAppearance, uh1.TextAppearance_MaterialComponents_Badge) : num6.intValue());
        Integer num7 = beVar.c;
        if (num7 != null) {
            this.b.c = num7;
        } else {
            int i17 = di1.Badge_badgeTextColor;
            boolean zHasValue2 = typedArrayD.hasValue(i17);
            be beVar14 = this.b;
            if (zHasValue2) {
                beVar14.c = Integer.valueOf(nx0.b(context, typedArrayD, i17).getDefaultColor());
            } else {
                int iIntValue = beVar14.d.intValue();
                TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(iIntValue, di1.TextAppearance);
                typedArrayObtainStyledAttributes.getDimension(di1.TextAppearance_android_textSize, qf.HUE_RED);
                ColorStateList colorStateListB = nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColor);
                nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColorHint);
                nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColorLink);
                typedArrayObtainStyledAttributes.getInt(di1.TextAppearance_android_textStyle, 0);
                typedArrayObtainStyledAttributes.getInt(di1.TextAppearance_android_typeface, 1);
                int i18 = di1.TextAppearance_fontFamily;
                i18 = typedArrayObtainStyledAttributes.hasValue(i18) ? i18 : di1.TextAppearance_android_fontFamily;
                typedArrayObtainStyledAttributes.getResourceId(i18, 0);
                typedArrayObtainStyledAttributes.getString(i18);
                typedArrayObtainStyledAttributes.getBoolean(di1.TextAppearance_textAllCaps, false);
                nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_shadowColor);
                typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowDx, qf.HUE_RED);
                typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowDy, qf.HUE_RED);
                typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowRadius, qf.HUE_RED);
                typedArrayObtainStyledAttributes.recycle();
                TypedArray typedArrayObtainStyledAttributes2 = context.obtainStyledAttributes(iIntValue, di1.MaterialTextAppearance);
                int i19 = di1.MaterialTextAppearance_android_letterSpacing;
                typedArrayObtainStyledAttributes2.hasValue(i19);
                typedArrayObtainStyledAttributes2.getFloat(i19, qf.HUE_RED);
                typedArrayObtainStyledAttributes2.recycle();
                this.b.c = Integer.valueOf(colorStateListB.getDefaultColor());
            }
        }
        be beVar15 = this.b;
        Integer num8 = beVar.s;
        beVar15.s = Integer.valueOf(num8 == null ? typedArrayD.getInt(di1.Badge_badgeGravity, 8388661) : num8.intValue());
        be beVar16 = this.b;
        Integer num9 = beVar.u;
        beVar16.u = Integer.valueOf(num9 == null ? typedArrayD.getDimensionPixelSize(di1.Badge_badgeWidePadding, resources.getDimensionPixelSize(ag1.mtrl_badge_long_text_horizontal_padding)) : num9.intValue());
        be beVar17 = this.b;
        Integer num10 = beVar.v;
        beVar17.v = Integer.valueOf(num10 == null ? typedArrayD.getDimensionPixelSize(di1.Badge_badgeVerticalPadding, resources.getDimensionPixelSize(ag1.m3_badge_with_text_vertical_padding)) : num10.intValue());
        be beVar18 = this.b;
        Integer num11 = beVar.w;
        beVar18.w = Integer.valueOf(num11 == null ? typedArrayD.getDimensionPixelOffset(di1.Badge_horizontalOffset, 0) : num11.intValue());
        be beVar19 = this.b;
        Integer num12 = beVar.x;
        beVar19.x = Integer.valueOf(num12 == null ? typedArrayD.getDimensionPixelOffset(di1.Badge_verticalOffset, 0) : num12.intValue());
        be beVar20 = this.b;
        Integer num13 = beVar.y;
        beVar20.y = Integer.valueOf(num13 == null ? typedArrayD.getDimensionPixelOffset(di1.Badge_horizontalOffsetWithText, beVar20.w.intValue()) : num13.intValue());
        be beVar21 = this.b;
        Integer num14 = beVar.z;
        beVar21.z = Integer.valueOf(num14 == null ? typedArrayD.getDimensionPixelOffset(di1.Badge_verticalOffsetWithText, beVar21.x.intValue()) : num14.intValue());
        be beVar22 = this.b;
        Integer num15 = beVar.C;
        beVar22.C = Integer.valueOf(num15 == null ? typedArrayD.getDimensionPixelOffset(di1.Badge_largeFontVerticalOffsetAdjustment, 0) : num15.intValue());
        be beVar23 = this.b;
        Integer num16 = beVar.A;
        beVar23.A = Integer.valueOf(num16 == null ? 0 : num16.intValue());
        be beVar24 = this.b;
        Integer num17 = beVar.B;
        beVar24.B = Integer.valueOf(num17 == null ? 0 : num17.intValue());
        be beVar25 = this.b;
        Boolean bool2 = beVar.D;
        beVar25.D = Boolean.valueOf(bool2 == null ? typedArrayD.getBoolean(di1.Badge_autoAdjustToWithinGrandparentBounds, false) : bool2.booleanValue());
        typedArrayD.recycle();
        Locale locale2 = beVar.n;
        be beVar26 = this.b;
        if (locale2 == null) {
            if (Build.VERSION.SDK_INT >= 24) {
                Locale.Category unused = Locale.Category.FORMAT;
                locale = Locale.getDefault(Locale.Category.FORMAT);
            } else {
                locale = Locale.getDefault();
            }
            beVar26.n = locale;
        } else {
            beVar26.n = locale2;
        }
        this.a = beVar;
    }
}
