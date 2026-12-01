package androidx.constraintlayout.core.motion.parse;

import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.parser.CLElement;
import androidx.constraintlayout.core.parser.CLKey;
import androidx.constraintlayout.core.parser.CLObject;
import androidx.constraintlayout.core.parser.CLParser;
import androidx.constraintlayout.core.parser.CLParsingException;
import defpackage.b2;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyParser {
    public static void main(String[] strArr) {
        parseAttributes("{frame:22,\ntarget:'widget1',\neasing:'easeIn',\ncurveFit:'spline',\nprogress:0.3,\nalpha:0.2,\nelevation:0.7,\nrotationZ:23,\nrotationX:25.0,\nrotationY:27.0,\npivotX:15,\npivotY:17,\npivotTarget:'32',\npathRotate:23,\nscaleX:0.5,\nscaleY:0.7,\ntranslationX:5,\ntranslationY:7,\ntranslationZ:11,\n}");
    }

    /* JADX WARN: Code duplicated, block: B:18:0x0052  */
    /* JADX WARN: Code duplicated, block: B:19:0x0054  */
    public static TypedBundle parseAttributes(String str) {
        TypedBundle typedBundle = new TypedBundle();
        try {
            CLObject cLObject = CLParser.parse(str);
            int size = cLObject.size();
            for (int i = 0; i < size; i++) {
                CLKey cLKey = (CLKey) cLObject.get(i);
                String strContent = cLKey.content();
                CLElement value = cLKey.getValue();
                int iE = b2.e(strContent);
                byte b = -1;
                if (iE == -1) {
                    System.err.println("unknown type " + strContent);
                } else {
                    if (iE == 100) {
                        b = 2;
                    } else if (iE != 101) {
                        switch (iE) {
                            case 301:
                            case 302:
                                b = 2;
                                break;
                            case 303:
                            case 304:
                            case 305:
                            case 306:
                            case 307:
                            case 308:
                            case 309:
                            case 310:
                            case 311:
                            case 312:
                            case 313:
                            case 314:
                            case 315:
                            case TypedValues.AttributesType.TYPE_PATH_ROTATE /* 316 */:
                                b = 4;
                                break;
                            case TypedValues.AttributesType.TYPE_EASING /* 317 */:
                            case TypedValues.AttributesType.TYPE_PIVOT_TARGET /* 318 */:
                                b = 8;
                                break;
                        }
                    } else {
                        b = 8;
                    }
                    if (b == 1) {
                        typedBundle.add(iE, cLObject.getBoolean(i));
                    } else if (b == 2) {
                        typedBundle.add(iE, value.getInt());
                        System.out.println("parse " + strContent + " INT_MASK > " + value.getInt());
                    } else if (b == 4) {
                        typedBundle.add(iE, value.getFloat());
                        System.out.println("parse " + strContent + " FLOAT_MASK > " + value.getFloat());
                    } else if (b == 8) {
                        typedBundle.add(iE, value.content());
                        System.out.println("parse " + strContent + " STRING_MASK > " + value.content());
                    }
                }
            }
            return typedBundle;
        } catch (CLParsingException e) {
            System.err.println(e.toString() + "\n" + Arrays.toString(e.getStackTrace()).replace("[", "   at ").replace(",", "\n   at").replace("]", ""));
            return typedBundle;
        }
    }
}
