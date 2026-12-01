package androidx.exifinterface.media;

import android.content.res.AssetManager;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.location.Location;
import android.media.MediaMetadataRetriever;
import android.os.Build;
import android.system.Os;
import android.system.OsConstants;
import android.util.Log;
import android.util.Pair;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.widgets.Optimizer;
import defpackage.b2;
import defpackage.b43;
import defpackage.cs;
import defpackage.gi0;
import defpackage.h70;
import defpackage.hv1;
import defpackage.i70;
import defpackage.j70;
import defpackage.jj1;
import defpackage.k70;
import defpackage.l70;
import defpackage.my1;
import defpackage.p11;
import defpackage.v20;
import java.io.BufferedInputStream;
import java.io.BufferedOutputStream;
import java.io.ByteArrayOutputStream;
import java.io.Closeable;
import java.io.EOFException;
import java.io.File;
import java.io.FileDescriptor;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.text.ParsePosition;
import java.text.SimpleDateFormat;
import java.util.Arrays;
import java.util.Collections;
import java.util.Date;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.TimeZone;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.zip.CRC32;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ExifInterface {
    public static final short ALTITUDE_ABOVE_SEA_LEVEL = 0;
    public static final short ALTITUDE_BELOW_SEA_LEVEL = 1;
    public static final int COLOR_SPACE_S_RGB = 1;
    public static final int COLOR_SPACE_UNCALIBRATED = 65535;
    public static final short CONTRAST_HARD = 2;
    public static final short CONTRAST_NORMAL = 0;
    public static final short CONTRAST_SOFT = 1;
    public static final int DATA_DEFLATE_ZIP = 8;
    public static final int DATA_HUFFMAN_COMPRESSED = 2;
    public static final int DATA_JPEG = 6;
    public static final int DATA_JPEG_COMPRESSED = 7;
    public static final int DATA_LOSSY_JPEG = 34892;
    public static final int DATA_PACK_BITS_COMPRESSED = 32773;
    public static final int DATA_UNCOMPRESSED = 1;
    public static final short EXPOSURE_MODE_AUTO = 0;
    public static final short EXPOSURE_MODE_AUTO_BRACKET = 2;
    public static final short EXPOSURE_MODE_MANUAL = 1;
    public static final short EXPOSURE_PROGRAM_ACTION = 6;
    public static final short EXPOSURE_PROGRAM_APERTURE_PRIORITY = 3;
    public static final short EXPOSURE_PROGRAM_CREATIVE = 5;
    public static final short EXPOSURE_PROGRAM_LANDSCAPE_MODE = 8;
    public static final short EXPOSURE_PROGRAM_MANUAL = 1;
    public static final short EXPOSURE_PROGRAM_NORMAL = 2;
    public static final short EXPOSURE_PROGRAM_NOT_DEFINED = 0;
    public static final short EXPOSURE_PROGRAM_PORTRAIT_MODE = 7;
    public static final short EXPOSURE_PROGRAM_SHUTTER_PRIORITY = 4;
    public static final short FILE_SOURCE_DSC = 3;
    public static final short FILE_SOURCE_OTHER = 0;
    public static final short FILE_SOURCE_REFLEX_SCANNER = 2;
    public static final short FILE_SOURCE_TRANSPARENT_SCANNER = 1;
    public static final short FLAG_FLASH_FIRED = 1;
    public static final short FLAG_FLASH_MODE_AUTO = 24;
    public static final short FLAG_FLASH_MODE_COMPULSORY_FIRING = 8;
    public static final short FLAG_FLASH_MODE_COMPULSORY_SUPPRESSION = 16;
    public static final short FLAG_FLASH_NO_FLASH_FUNCTION = 32;
    public static final short FLAG_FLASH_RED_EYE_SUPPORTED = 64;
    public static final short FLAG_FLASH_RETURN_LIGHT_DETECTED = 6;
    public static final short FLAG_FLASH_RETURN_LIGHT_NOT_DETECTED = 4;
    public static final short FORMAT_CHUNKY = 1;
    public static final short FORMAT_PLANAR = 2;
    public static final short GAIN_CONTROL_HIGH_GAIN_DOWN = 4;
    public static final short GAIN_CONTROL_HIGH_GAIN_UP = 2;
    public static final short GAIN_CONTROL_LOW_GAIN_DOWN = 3;
    public static final short GAIN_CONTROL_LOW_GAIN_UP = 1;
    public static final short GAIN_CONTROL_NONE = 0;
    public static final String GPS_DIRECTION_MAGNETIC = "M";
    public static final String GPS_DIRECTION_TRUE = "T";
    public static final String GPS_DISTANCE_KILOMETERS = "K";
    public static final String GPS_DISTANCE_MILES = "M";
    public static final String GPS_DISTANCE_NAUTICAL_MILES = "N";
    public static final String GPS_MEASUREMENT_2D = "2";
    public static final String GPS_MEASUREMENT_3D = "3";
    public static final short GPS_MEASUREMENT_DIFFERENTIAL_CORRECTED = 1;
    public static final String GPS_MEASUREMENT_INTERRUPTED = "V";
    public static final String GPS_MEASUREMENT_IN_PROGRESS = "A";
    public static final short GPS_MEASUREMENT_NO_DIFFERENTIAL = 0;
    public static final String GPS_SPEED_KILOMETERS_PER_HOUR = "K";
    public static final String GPS_SPEED_KNOTS = "N";
    public static final String GPS_SPEED_MILES_PER_HOUR = "M";
    public static final String LATITUDE_NORTH = "N";
    public static final String LATITUDE_SOUTH = "S";
    public static final short LIGHT_SOURCE_CLOUDY_WEATHER = 10;
    public static final short LIGHT_SOURCE_COOL_WHITE_FLUORESCENT = 14;
    public static final short LIGHT_SOURCE_D50 = 23;
    public static final short LIGHT_SOURCE_D55 = 20;
    public static final short LIGHT_SOURCE_D65 = 21;
    public static final short LIGHT_SOURCE_D75 = 22;
    public static final short LIGHT_SOURCE_DAYLIGHT = 1;
    public static final short LIGHT_SOURCE_DAYLIGHT_FLUORESCENT = 12;
    public static final short LIGHT_SOURCE_DAY_WHITE_FLUORESCENT = 13;
    public static final short LIGHT_SOURCE_FINE_WEATHER = 9;
    public static final short LIGHT_SOURCE_FLASH = 4;
    public static final short LIGHT_SOURCE_FLUORESCENT = 2;
    public static final short LIGHT_SOURCE_ISO_STUDIO_TUNGSTEN = 24;
    public static final short LIGHT_SOURCE_OTHER = 255;
    public static final short LIGHT_SOURCE_SHADE = 11;
    public static final short LIGHT_SOURCE_STANDARD_LIGHT_A = 17;
    public static final short LIGHT_SOURCE_STANDARD_LIGHT_B = 18;
    public static final short LIGHT_SOURCE_STANDARD_LIGHT_C = 19;
    public static final short LIGHT_SOURCE_TUNGSTEN = 3;
    public static final short LIGHT_SOURCE_UNKNOWN = 0;
    public static final short LIGHT_SOURCE_WARM_WHITE_FLUORESCENT = 16;
    public static final short LIGHT_SOURCE_WHITE_FLUORESCENT = 15;
    public static final String LONGITUDE_EAST = "E";
    public static final String LONGITUDE_WEST = "W";
    public static final short METERING_MODE_AVERAGE = 1;
    public static final short METERING_MODE_CENTER_WEIGHT_AVERAGE = 2;
    public static final short METERING_MODE_MULTI_SPOT = 4;
    public static final short METERING_MODE_OTHER = 255;
    public static final short METERING_MODE_PARTIAL = 6;
    public static final short METERING_MODE_PATTERN = 5;
    public static final short METERING_MODE_SPOT = 3;
    public static final short METERING_MODE_UNKNOWN = 0;
    public static final int ORIENTATION_FLIP_HORIZONTAL = 2;
    public static final int ORIENTATION_FLIP_VERTICAL = 4;
    public static final int ORIENTATION_NORMAL = 1;
    public static final int ORIENTATION_ROTATE_180 = 3;
    public static final int ORIENTATION_ROTATE_270 = 8;
    public static final int ORIENTATION_ROTATE_90 = 6;
    public static final int ORIENTATION_TRANSPOSE = 5;
    public static final int ORIENTATION_TRANSVERSE = 7;
    public static final int ORIENTATION_UNDEFINED = 0;
    public static final int ORIGINAL_RESOLUTION_IMAGE = 0;
    public static final int PHOTOMETRIC_INTERPRETATION_BLACK_IS_ZERO = 1;
    public static final int PHOTOMETRIC_INTERPRETATION_RGB = 2;
    public static final int PHOTOMETRIC_INTERPRETATION_WHITE_IS_ZERO = 0;
    public static final int PHOTOMETRIC_INTERPRETATION_YCBCR = 6;
    public static final int REDUCED_RESOLUTION_IMAGE = 1;
    public static final short RENDERED_PROCESS_CUSTOM = 1;
    public static final short RENDERED_PROCESS_NORMAL = 0;
    public static final short RESOLUTION_UNIT_CENTIMETERS = 3;
    public static final short RESOLUTION_UNIT_INCHES = 2;
    public static final SimpleDateFormat S;
    public static final short SATURATION_HIGH = 0;
    public static final short SATURATION_LOW = 0;
    public static final short SATURATION_NORMAL = 0;
    public static final short SCENE_CAPTURE_TYPE_LANDSCAPE = 1;
    public static final short SCENE_CAPTURE_TYPE_NIGHT = 3;
    public static final short SCENE_CAPTURE_TYPE_PORTRAIT = 2;
    public static final short SCENE_CAPTURE_TYPE_STANDARD = 0;
    public static final short SCENE_TYPE_DIRECTLY_PHOTOGRAPHED = 1;
    public static final short SENSITIVITY_TYPE_ISO_SPEED = 3;
    public static final short SENSITIVITY_TYPE_REI = 2;
    public static final short SENSITIVITY_TYPE_REI_AND_ISO = 6;
    public static final short SENSITIVITY_TYPE_SOS = 1;
    public static final short SENSITIVITY_TYPE_SOS_AND_ISO = 5;
    public static final short SENSITIVITY_TYPE_SOS_AND_REI = 4;
    public static final short SENSITIVITY_TYPE_SOS_AND_REI_AND_ISO = 7;
    public static final short SENSITIVITY_TYPE_UNKNOWN = 0;
    public static final short SENSOR_TYPE_COLOR_SEQUENTIAL = 5;
    public static final short SENSOR_TYPE_COLOR_SEQUENTIAL_LINEAR = 8;
    public static final short SENSOR_TYPE_NOT_DEFINED = 1;
    public static final short SENSOR_TYPE_ONE_CHIP = 2;
    public static final short SENSOR_TYPE_THREE_CHIP = 4;
    public static final short SENSOR_TYPE_TRILINEAR = 7;
    public static final short SENSOR_TYPE_TWO_CHIP = 3;
    public static final short SHARPNESS_HARD = 2;
    public static final short SHARPNESS_NORMAL = 0;
    public static final short SHARPNESS_SOFT = 1;
    public static final int STREAM_TYPE_EXIF_DATA_ONLY = 1;
    public static final int STREAM_TYPE_FULL_IMAGE_DATA = 0;
    public static final short SUBJECT_DISTANCE_RANGE_CLOSE_VIEW = 2;
    public static final short SUBJECT_DISTANCE_RANGE_DISTANT_VIEW = 3;
    public static final short SUBJECT_DISTANCE_RANGE_MACRO = 1;
    public static final short SUBJECT_DISTANCE_RANGE_UNKNOWN = 0;
    public static final SimpleDateFormat T;
    public static final String TAG_APERTURE_VALUE = "ApertureValue";
    public static final String TAG_ARTIST = "Artist";
    public static final String TAG_BITS_PER_SAMPLE = "BitsPerSample";
    public static final String TAG_BODY_SERIAL_NUMBER = "BodySerialNumber";
    public static final String TAG_BRIGHTNESS_VALUE = "BrightnessValue";

    @Deprecated
    public static final String TAG_CAMARA_OWNER_NAME = "CameraOwnerName";
    public static final String TAG_CAMERA_OWNER_NAME = "CameraOwnerName";
    public static final String TAG_CFA_PATTERN = "CFAPattern";
    public static final String TAG_COLOR_SPACE = "ColorSpace";
    public static final String TAG_COMPONENTS_CONFIGURATION = "ComponentsConfiguration";
    public static final String TAG_COMPRESSED_BITS_PER_PIXEL = "CompressedBitsPerPixel";
    public static final String TAG_COMPRESSION = "Compression";
    public static final String TAG_CONTRAST = "Contrast";
    public static final String TAG_COPYRIGHT = "Copyright";
    public static final String TAG_CUSTOM_RENDERED = "CustomRendered";
    public static final String TAG_DATETIME = "DateTime";
    public static final String TAG_DATETIME_DIGITIZED = "DateTimeDigitized";
    public static final String TAG_DATETIME_ORIGINAL = "DateTimeOriginal";
    public static final String TAG_DEFAULT_CROP_SIZE = "DefaultCropSize";
    public static final String TAG_DEVICE_SETTING_DESCRIPTION = "DeviceSettingDescription";
    public static final String TAG_DIGITAL_ZOOM_RATIO = "DigitalZoomRatio";
    public static final String TAG_DNG_VERSION = "DNGVersion";
    public static final String TAG_EXIF_VERSION = "ExifVersion";
    public static final String TAG_EXPOSURE_BIAS_VALUE = "ExposureBiasValue";
    public static final String TAG_EXPOSURE_INDEX = "ExposureIndex";
    public static final String TAG_EXPOSURE_MODE = "ExposureMode";
    public static final String TAG_EXPOSURE_PROGRAM = "ExposureProgram";
    public static final String TAG_EXPOSURE_TIME = "ExposureTime";
    public static final String TAG_FILE_SOURCE = "FileSource";
    public static final String TAG_FLASH = "Flash";
    public static final String TAG_FLASHPIX_VERSION = "FlashpixVersion";
    public static final String TAG_FLASH_ENERGY = "FlashEnergy";
    public static final String TAG_FOCAL_LENGTH = "FocalLength";
    public static final String TAG_FOCAL_LENGTH_IN_35MM_FILM = "FocalLengthIn35mmFilm";
    public static final String TAG_FOCAL_PLANE_RESOLUTION_UNIT = "FocalPlaneResolutionUnit";
    public static final String TAG_FOCAL_PLANE_X_RESOLUTION = "FocalPlaneXResolution";
    public static final String TAG_FOCAL_PLANE_Y_RESOLUTION = "FocalPlaneYResolution";
    public static final String TAG_F_NUMBER = "FNumber";
    public static final String TAG_GAIN_CONTROL = "GainControl";
    public static final String TAG_GAMMA = "Gamma";
    public static final String TAG_GPS_ALTITUDE = "GPSAltitude";
    public static final String TAG_GPS_ALTITUDE_REF = "GPSAltitudeRef";
    public static final String TAG_GPS_AREA_INFORMATION = "GPSAreaInformation";
    public static final String TAG_GPS_DATESTAMP = "GPSDateStamp";
    public static final String TAG_GPS_DEST_BEARING = "GPSDestBearing";
    public static final String TAG_GPS_DEST_BEARING_REF = "GPSDestBearingRef";
    public static final String TAG_GPS_DEST_DISTANCE = "GPSDestDistance";
    public static final String TAG_GPS_DEST_DISTANCE_REF = "GPSDestDistanceRef";
    public static final String TAG_GPS_DEST_LATITUDE = "GPSDestLatitude";
    public static final String TAG_GPS_DEST_LATITUDE_REF = "GPSDestLatitudeRef";
    public static final String TAG_GPS_DEST_LONGITUDE = "GPSDestLongitude";
    public static final String TAG_GPS_DEST_LONGITUDE_REF = "GPSDestLongitudeRef";
    public static final String TAG_GPS_DIFFERENTIAL = "GPSDifferential";
    public static final String TAG_GPS_DOP = "GPSDOP";
    public static final String TAG_GPS_H_POSITIONING_ERROR = "GPSHPositioningError";
    public static final String TAG_GPS_IMG_DIRECTION = "GPSImgDirection";
    public static final String TAG_GPS_IMG_DIRECTION_REF = "GPSImgDirectionRef";
    public static final String TAG_GPS_LATITUDE = "GPSLatitude";
    public static final String TAG_GPS_LATITUDE_REF = "GPSLatitudeRef";
    public static final String TAG_GPS_LONGITUDE = "GPSLongitude";
    public static final String TAG_GPS_LONGITUDE_REF = "GPSLongitudeRef";
    public static final String TAG_GPS_MAP_DATUM = "GPSMapDatum";
    public static final String TAG_GPS_MEASURE_MODE = "GPSMeasureMode";
    public static final String TAG_GPS_PROCESSING_METHOD = "GPSProcessingMethod";
    public static final String TAG_GPS_SATELLITES = "GPSSatellites";
    public static final String TAG_GPS_SPEED = "GPSSpeed";
    public static final String TAG_GPS_SPEED_REF = "GPSSpeedRef";
    public static final String TAG_GPS_STATUS = "GPSStatus";
    public static final String TAG_GPS_TIMESTAMP = "GPSTimeStamp";
    public static final String TAG_GPS_TRACK = "GPSTrack";
    public static final String TAG_GPS_TRACK_REF = "GPSTrackRef";
    public static final String TAG_GPS_VERSION_ID = "GPSVersionID";
    public static final String TAG_IMAGE_DESCRIPTION = "ImageDescription";
    public static final String TAG_IMAGE_LENGTH = "ImageLength";
    public static final String TAG_IMAGE_UNIQUE_ID = "ImageUniqueID";
    public static final String TAG_IMAGE_WIDTH = "ImageWidth";
    public static final String TAG_INTEROPERABILITY_INDEX = "InteroperabilityIndex";
    public static final String TAG_ISO_SPEED = "ISOSpeed";
    public static final String TAG_ISO_SPEED_LATITUDE_YYY = "ISOSpeedLatitudeyyy";
    public static final String TAG_ISO_SPEED_LATITUDE_ZZZ = "ISOSpeedLatitudezzz";

    @Deprecated
    public static final String TAG_ISO_SPEED_RATINGS = "ISOSpeedRatings";
    public static final String TAG_JPEG_INTERCHANGE_FORMAT = "JPEGInterchangeFormat";
    public static final String TAG_JPEG_INTERCHANGE_FORMAT_LENGTH = "JPEGInterchangeFormatLength";
    public static final String TAG_LENS_MAKE = "LensMake";
    public static final String TAG_LENS_MODEL = "LensModel";
    public static final String TAG_LENS_SERIAL_NUMBER = "LensSerialNumber";
    public static final String TAG_LENS_SPECIFICATION = "LensSpecification";
    public static final String TAG_LIGHT_SOURCE = "LightSource";
    public static final String TAG_MAKE = "Make";
    public static final String TAG_MAKER_NOTE = "MakerNote";
    public static final String TAG_MAX_APERTURE_VALUE = "MaxApertureValue";
    public static final String TAG_METERING_MODE = "MeteringMode";
    public static final String TAG_MODEL = "Model";
    public static final String TAG_NEW_SUBFILE_TYPE = "NewSubfileType";
    public static final String TAG_OECF = "OECF";
    public static final String TAG_OFFSET_TIME = "OffsetTime";
    public static final String TAG_OFFSET_TIME_DIGITIZED = "OffsetTimeDigitized";
    public static final String TAG_OFFSET_TIME_ORIGINAL = "OffsetTimeOriginal";
    public static final String TAG_ORF_ASPECT_FRAME = "AspectFrame";
    public static final String TAG_ORF_PREVIEW_IMAGE_LENGTH = "PreviewImageLength";
    public static final String TAG_ORF_PREVIEW_IMAGE_START = "PreviewImageStart";
    public static final String TAG_ORF_THUMBNAIL_IMAGE = "ThumbnailImage";
    public static final String TAG_ORIENTATION = "Orientation";
    public static final String TAG_PHOTOGRAPHIC_SENSITIVITY = "PhotographicSensitivity";
    public static final String TAG_PHOTOMETRIC_INTERPRETATION = "PhotometricInterpretation";
    public static final String TAG_PIXEL_X_DIMENSION = "PixelXDimension";
    public static final String TAG_PIXEL_Y_DIMENSION = "PixelYDimension";
    public static final String TAG_PLANAR_CONFIGURATION = "PlanarConfiguration";
    public static final String TAG_PRIMARY_CHROMATICITIES = "PrimaryChromaticities";
    public static final String TAG_RECOMMENDED_EXPOSURE_INDEX = "RecommendedExposureIndex";
    public static final String TAG_REFERENCE_BLACK_WHITE = "ReferenceBlackWhite";
    public static final String TAG_RELATED_SOUND_FILE = "RelatedSoundFile";
    public static final String TAG_RESOLUTION_UNIT = "ResolutionUnit";
    public static final String TAG_ROWS_PER_STRIP = "RowsPerStrip";
    public static final String TAG_RW2_ISO = "ISO";
    public static final String TAG_RW2_JPG_FROM_RAW = "JpgFromRaw";
    public static final String TAG_RW2_SENSOR_BOTTOM_BORDER = "SensorBottomBorder";
    public static final String TAG_RW2_SENSOR_LEFT_BORDER = "SensorLeftBorder";
    public static final String TAG_RW2_SENSOR_RIGHT_BORDER = "SensorRightBorder";
    public static final String TAG_RW2_SENSOR_TOP_BORDER = "SensorTopBorder";
    public static final String TAG_SAMPLES_PER_PIXEL = "SamplesPerPixel";
    public static final String TAG_SATURATION = "Saturation";
    public static final String TAG_SCENE_CAPTURE_TYPE = "SceneCaptureType";
    public static final String TAG_SCENE_TYPE = "SceneType";
    public static final String TAG_SENSING_METHOD = "SensingMethod";
    public static final String TAG_SENSITIVITY_TYPE = "SensitivityType";
    public static final String TAG_SHARPNESS = "Sharpness";
    public static final String TAG_SHUTTER_SPEED_VALUE = "ShutterSpeedValue";
    public static final String TAG_SOFTWARE = "Software";
    public static final String TAG_SPATIAL_FREQUENCY_RESPONSE = "SpatialFrequencyResponse";
    public static final String TAG_SPECTRAL_SENSITIVITY = "SpectralSensitivity";
    public static final String TAG_STANDARD_OUTPUT_SENSITIVITY = "StandardOutputSensitivity";
    public static final String TAG_STRIP_BYTE_COUNTS = "StripByteCounts";
    public static final String TAG_STRIP_OFFSETS = "StripOffsets";
    public static final String TAG_SUBFILE_TYPE = "SubfileType";
    public static final String TAG_SUBJECT_AREA = "SubjectArea";
    public static final String TAG_SUBJECT_DISTANCE = "SubjectDistance";
    public static final String TAG_SUBJECT_DISTANCE_RANGE = "SubjectDistanceRange";
    public static final String TAG_SUBJECT_LOCATION = "SubjectLocation";
    public static final String TAG_SUBSEC_TIME = "SubSecTime";
    public static final String TAG_SUBSEC_TIME_DIGITIZED = "SubSecTimeDigitized";
    public static final String TAG_SUBSEC_TIME_ORIGINAL = "SubSecTimeOriginal";
    public static final String TAG_THUMBNAIL_IMAGE_LENGTH = "ThumbnailImageLength";
    public static final String TAG_THUMBNAIL_IMAGE_WIDTH = "ThumbnailImageWidth";
    public static final String TAG_THUMBNAIL_ORIENTATION = "ThumbnailOrientation";
    public static final String TAG_TRANSFER_FUNCTION = "TransferFunction";
    public static final String TAG_USER_COMMENT = "UserComment";
    public static final String TAG_WHITE_BALANCE = "WhiteBalance";
    public static final String TAG_WHITE_POINT = "WhitePoint";
    public static final String TAG_XMP = "Xmp";
    public static final String TAG_X_RESOLUTION = "XResolution";
    public static final String TAG_Y_CB_CR_COEFFICIENTS = "YCbCrCoefficients";
    public static final String TAG_Y_CB_CR_POSITIONING = "YCbCrPositioning";
    public static final String TAG_Y_CB_CR_SUB_SAMPLING = "YCbCrSubSampling";
    public static final String TAG_Y_RESOLUTION = "YResolution";

    @Deprecated
    public static final int WHITEBALANCE_AUTO = 0;

    @Deprecated
    public static final int WHITEBALANCE_MANUAL = 1;
    public static final short WHITE_BALANCE_AUTO = 0;
    public static final short WHITE_BALANCE_MANUAL = 1;
    public static final j70 X;
    public static final j70[][] Y;
    public static final short Y_CB_CR_POSITIONING_CENTERED = 1;
    public static final short Y_CB_CR_POSITIONING_CO_SITED = 2;
    public static final j70[] Z;
    public static final HashMap[] a0;
    public static final HashMap[] b0;
    public static final Set c0;
    public static final HashMap d0;
    public static final Charset e0;
    public static final byte[] f0;
    public static final byte[] g0;
    public static final Pattern h0;
    public static final Pattern i0;
    public static final Pattern j0;
    public static final Pattern k0;
    public String a;
    public FileDescriptor b;
    public AssetManager.AssetInputStream c;
    public int d;
    public final boolean e;
    public final HashMap[] f;
    public final HashSet g;
    public ByteOrder h;
    public boolean i;
    public boolean j;
    public boolean k;
    public int l;
    public int m;
    public byte[] n;
    public int o;
    public int p;
    public int q;
    public int r;
    public int s;
    public boolean t;
    public i70 u;
    public boolean v;
    public static final boolean w = Log.isLoggable("ExifInterface", 3);
    public static final List x = Arrays.asList(1, 6, 3, 8);
    public static final List y = Arrays.asList(2, 7, 4, 5);
    public static final int[] BITS_PER_SAMPLE_RGB = {8, 8, 8};
    public static final int[] BITS_PER_SAMPLE_GREYSCALE_1 = {4};
    public static final int[] BITS_PER_SAMPLE_GREYSCALE_2 = {8};
    public static final byte[] z = {-1, -40, -1};
    public static final byte[] A = {102, 116, 121, 112};
    public static final byte[] B = {109, 105, 102, 49};
    public static final byte[] C = {104, 101, 105, 99};
    public static final byte[] D = {97, 118, 105, 102};
    public static final byte[] E = {97, 118, 105, 115};
    public static final byte[] F = {79, 76, 89, 77, 80, 0};
    public static final byte[] G = {79, 76, 89, 77, 80, 85, 83, 0, 73, 73};
    public static final byte[] H = {-119, 80, 78, 71, 13, 10, 26, 10};
    public static final byte[] I = "XML:com.adobe.xmp\u0000\u0000\u0000\u0000\u0000".getBytes(StandardCharsets.UTF_8);
    public static final byte[] J = {82, 73, 70, 70};
    public static final byte[] K = {87, 69, 66, 80};
    public static final byte[] L = {69, 88, 73, 70};
    public static final byte[] M = {-99, 1, 42};
    public static final byte[] N = "VP8X".getBytes(Charset.defaultCharset());
    public static final byte[] O = "VP8L".getBytes(Charset.defaultCharset());
    public static final byte[] P = "VP8 ".getBytes(Charset.defaultCharset());
    public static final byte[] Q = "ANIM".getBytes(Charset.defaultCharset());
    public static final byte[] R = "ANMF".getBytes(Charset.defaultCharset());
    public static final String[] U = {"", "BYTE", "STRING", "USHORT", "ULONG", "URATIONAL", "SBYTE", "UNDEFINED", "SSHORT", "SLONG", "SRATIONAL", "SINGLE", "DOUBLE", "IFD"};
    public static final int[] V = {0, 1, 1, 2, 4, 8, 1, 1, 2, 4, 8, 4, 8, 1};
    public static final byte[] W = {65, 83, 67, 73, 73, 0, 0, 0};

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface ExifStreamType {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface IfdType {
    }

    static {
        j70[] j70VarArr = {new j70(TAG_NEW_SUBFILE_TYPE, 254, 4), new j70(TAG_SUBFILE_TYPE, p11.ACTION_MASK, 4), new j70(256, 3, 4, TAG_IMAGE_WIDTH), new j70(Optimizer.OPTIMIZATION_STANDARD, 3, 4, TAG_IMAGE_LENGTH), new j70(TAG_BITS_PER_SAMPLE, 258, 3), new j70(TAG_COMPRESSION, 259, 3), new j70(TAG_PHOTOMETRIC_INTERPRETATION, 262, 3), new j70(TAG_IMAGE_DESCRIPTION, 270, 2), new j70(TAG_MAKE, 271, 2), new j70(TAG_MODEL, 272, 2), new j70(273, 3, 4, TAG_STRIP_OFFSETS), new j70(TAG_ORIENTATION, 274, 3), new j70(TAG_SAMPLES_PER_PIXEL, 277, 3), new j70(278, 3, 4, TAG_ROWS_PER_STRIP), new j70(279, 3, 4, TAG_STRIP_BYTE_COUNTS), new j70(TAG_X_RESOLUTION, 282, 5), new j70(TAG_Y_RESOLUTION, 283, 5), new j70(TAG_PLANAR_CONFIGURATION, 284, 3), new j70(TAG_RESOLUTION_UNIT, 296, 3), new j70(TAG_TRANSFER_FUNCTION, 301, 3), new j70(TAG_SOFTWARE, 305, 2), new j70(TAG_DATETIME, 306, 2), new j70(TAG_ARTIST, 315, 2), new j70(TAG_WHITE_POINT, TypedValues.AttributesType.TYPE_PIVOT_TARGET, 5), new j70(TAG_PRIMARY_CHROMATICITIES, 319, 5), new j70("SubIFDPointer", 330, 4), new j70(TAG_JPEG_INTERCHANGE_FORMAT, 513, 4), new j70(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH, 514, 4), new j70(TAG_Y_CB_CR_COEFFICIENTS, 529, 5), new j70(TAG_Y_CB_CR_SUB_SAMPLING, 530, 3), new j70(TAG_Y_CB_CR_POSITIONING, 531, 3), new j70(TAG_REFERENCE_BLACK_WHITE, 532, 5), new j70(TAG_COPYRIGHT, 33432, 2), new j70("ExifIFDPointer", 34665, 4), new j70("GPSInfoIFDPointer", 34853, 4), new j70(TAG_RW2_SENSOR_TOP_BORDER, 4, 4), new j70(TAG_RW2_SENSOR_LEFT_BORDER, 5, 4), new j70(TAG_RW2_SENSOR_BOTTOM_BORDER, 6, 4), new j70(TAG_RW2_SENSOR_RIGHT_BORDER, 7, 4), new j70(TAG_RW2_ISO, 23, 3), new j70(TAG_RW2_JPG_FROM_RAW, 46, 7), new j70(TAG_XMP, TypedValues.TransitionType.TYPE_DURATION, 1)};
        j70[] j70VarArr2 = {new j70(TAG_EXPOSURE_TIME, 33434, 5), new j70(TAG_F_NUMBER, 33437, 5), new j70(TAG_EXPOSURE_PROGRAM, 34850, 3), new j70(TAG_SPECTRAL_SENSITIVITY, 34852, 2), new j70(TAG_PHOTOGRAPHIC_SENSITIVITY, 34855, 3), new j70(TAG_OECF, 34856, 7), new j70(TAG_SENSITIVITY_TYPE, 34864, 3), new j70(TAG_STANDARD_OUTPUT_SENSITIVITY, 34865, 4), new j70(TAG_RECOMMENDED_EXPOSURE_INDEX, 34866, 4), new j70(TAG_ISO_SPEED, 34867, 4), new j70(TAG_ISO_SPEED_LATITUDE_YYY, 34868, 4), new j70(TAG_ISO_SPEED_LATITUDE_ZZZ, 34869, 4), new j70(TAG_EXIF_VERSION, 36864, 2), new j70(TAG_DATETIME_ORIGINAL, 36867, 2), new j70(TAG_DATETIME_DIGITIZED, 36868, 2), new j70(TAG_OFFSET_TIME, 36880, 2), new j70(TAG_OFFSET_TIME_ORIGINAL, 36881, 2), new j70(TAG_OFFSET_TIME_DIGITIZED, 36882, 2), new j70(TAG_COMPONENTS_CONFIGURATION, 37121, 7), new j70(TAG_COMPRESSED_BITS_PER_PIXEL, 37122, 5), new j70(TAG_SHUTTER_SPEED_VALUE, 37377, 10), new j70(TAG_APERTURE_VALUE, 37378, 5), new j70(TAG_BRIGHTNESS_VALUE, 37379, 10), new j70(TAG_EXPOSURE_BIAS_VALUE, 37380, 10), new j70(TAG_MAX_APERTURE_VALUE, 37381, 5), new j70(TAG_SUBJECT_DISTANCE, 37382, 5), new j70(TAG_METERING_MODE, 37383, 3), new j70(TAG_LIGHT_SOURCE, 37384, 3), new j70(TAG_FLASH, 37385, 3), new j70(TAG_FOCAL_LENGTH, 37386, 5), new j70(TAG_SUBJECT_AREA, 37396, 3), new j70(TAG_MAKER_NOTE, 37500, 7), new j70(TAG_USER_COMMENT, 37510, 7), new j70(TAG_SUBSEC_TIME, 37520, 2), new j70(TAG_SUBSEC_TIME_ORIGINAL, 37521, 2), new j70(TAG_SUBSEC_TIME_DIGITIZED, 37522, 2), new j70(TAG_FLASHPIX_VERSION, 40960, 7), new j70(TAG_COLOR_SPACE, 40961, 3), new j70(40962, 3, 4, TAG_PIXEL_X_DIMENSION), new j70(40963, 3, 4, TAG_PIXEL_Y_DIMENSION), new j70(TAG_RELATED_SOUND_FILE, 40964, 2), new j70("InteroperabilityIFDPointer", 40965, 4), new j70(TAG_FLASH_ENERGY, 41483, 5), new j70(TAG_SPATIAL_FREQUENCY_RESPONSE, 41484, 7), new j70(TAG_FOCAL_PLANE_X_RESOLUTION, 41486, 5), new j70(TAG_FOCAL_PLANE_Y_RESOLUTION, 41487, 5), new j70(TAG_FOCAL_PLANE_RESOLUTION_UNIT, 41488, 3), new j70(TAG_SUBJECT_LOCATION, 41492, 3), new j70(TAG_EXPOSURE_INDEX, 41493, 5), new j70(TAG_SENSING_METHOD, 41495, 3), new j70(TAG_FILE_SOURCE, 41728, 7), new j70(TAG_SCENE_TYPE, 41729, 7), new j70(TAG_CFA_PATTERN, 41730, 7), new j70(TAG_CUSTOM_RENDERED, 41985, 3), new j70(TAG_EXPOSURE_MODE, 41986, 3), new j70(TAG_WHITE_BALANCE, 41987, 3), new j70(TAG_DIGITAL_ZOOM_RATIO, 41988, 5), new j70(TAG_FOCAL_LENGTH_IN_35MM_FILM, 41989, 3), new j70(TAG_SCENE_CAPTURE_TYPE, 41990, 3), new j70(TAG_GAIN_CONTROL, 41991, 3), new j70(TAG_CONTRAST, 41992, 3), new j70(TAG_SATURATION, 41993, 3), new j70(TAG_SHARPNESS, 41994, 3), new j70(TAG_DEVICE_SETTING_DESCRIPTION, 41995, 7), new j70(TAG_SUBJECT_DISTANCE_RANGE, 41996, 3), new j70(TAG_IMAGE_UNIQUE_ID, 42016, 2), new j70("CameraOwnerName", 42032, 2), new j70(TAG_BODY_SERIAL_NUMBER, 42033, 2), new j70(TAG_LENS_SPECIFICATION, 42034, 5), new j70(TAG_LENS_MAKE, 42035, 2), new j70(TAG_LENS_MODEL, 42036, 2), new j70(TAG_GAMMA, 42240, 5), new j70(TAG_DNG_VERSION, 50706, 1), new j70(50720, 3, 4, TAG_DEFAULT_CROP_SIZE)};
        j70[] j70VarArr3 = {new j70(TAG_GPS_VERSION_ID, 0, 1), new j70(TAG_GPS_LATITUDE_REF, 1, 2), new j70(2, 5, 10, TAG_GPS_LATITUDE), new j70(TAG_GPS_LONGITUDE_REF, 3, 2), new j70(4, 5, 10, TAG_GPS_LONGITUDE), new j70(TAG_GPS_ALTITUDE_REF, 5, 1), new j70(TAG_GPS_ALTITUDE, 6, 5), new j70(TAG_GPS_TIMESTAMP, 7, 5), new j70(TAG_GPS_SATELLITES, 8, 2), new j70(TAG_GPS_STATUS, 9, 2), new j70(TAG_GPS_MEASURE_MODE, 10, 2), new j70(TAG_GPS_DOP, 11, 5), new j70(TAG_GPS_SPEED_REF, 12, 2), new j70(TAG_GPS_SPEED, 13, 5), new j70(TAG_GPS_TRACK_REF, 14, 2), new j70(TAG_GPS_TRACK, 15, 5), new j70(TAG_GPS_IMG_DIRECTION_REF, 16, 2), new j70(TAG_GPS_IMG_DIRECTION, 17, 5), new j70(TAG_GPS_MAP_DATUM, 18, 2), new j70(TAG_GPS_DEST_LATITUDE_REF, 19, 2), new j70(TAG_GPS_DEST_LATITUDE, 20, 5), new j70(TAG_GPS_DEST_LONGITUDE_REF, 21, 2), new j70(TAG_GPS_DEST_LONGITUDE, 22, 5), new j70(TAG_GPS_DEST_BEARING_REF, 23, 2), new j70(TAG_GPS_DEST_BEARING, 24, 5), new j70(TAG_GPS_DEST_DISTANCE_REF, 25, 2), new j70(TAG_GPS_DEST_DISTANCE, 26, 5), new j70(TAG_GPS_PROCESSING_METHOD, 27, 7), new j70(TAG_GPS_AREA_INFORMATION, 28, 7), new j70(TAG_GPS_DATESTAMP, 29, 2), new j70(TAG_GPS_DIFFERENTIAL, 30, 3), new j70(TAG_GPS_H_POSITIONING_ERROR, 31, 5)};
        j70[] j70VarArr4 = {new j70(TAG_INTEROPERABILITY_INDEX, 1, 2)};
        j70[] j70VarArr5 = {new j70(TAG_NEW_SUBFILE_TYPE, 254, 4), new j70(TAG_SUBFILE_TYPE, p11.ACTION_MASK, 4), new j70(256, 3, 4, TAG_THUMBNAIL_IMAGE_WIDTH), new j70(Optimizer.OPTIMIZATION_STANDARD, 3, 4, TAG_THUMBNAIL_IMAGE_LENGTH), new j70(TAG_BITS_PER_SAMPLE, 258, 3), new j70(TAG_COMPRESSION, 259, 3), new j70(TAG_PHOTOMETRIC_INTERPRETATION, 262, 3), new j70(TAG_IMAGE_DESCRIPTION, 270, 2), new j70(TAG_MAKE, 271, 2), new j70(TAG_MODEL, 272, 2), new j70(273, 3, 4, TAG_STRIP_OFFSETS), new j70(TAG_THUMBNAIL_ORIENTATION, 274, 3), new j70(TAG_SAMPLES_PER_PIXEL, 277, 3), new j70(278, 3, 4, TAG_ROWS_PER_STRIP), new j70(279, 3, 4, TAG_STRIP_BYTE_COUNTS), new j70(TAG_X_RESOLUTION, 282, 5), new j70(TAG_Y_RESOLUTION, 283, 5), new j70(TAG_PLANAR_CONFIGURATION, 284, 3), new j70(TAG_RESOLUTION_UNIT, 296, 3), new j70(TAG_TRANSFER_FUNCTION, 301, 3), new j70(TAG_SOFTWARE, 305, 2), new j70(TAG_DATETIME, 306, 2), new j70(TAG_ARTIST, 315, 2), new j70(TAG_WHITE_POINT, TypedValues.AttributesType.TYPE_PIVOT_TARGET, 5), new j70(TAG_PRIMARY_CHROMATICITIES, 319, 5), new j70("SubIFDPointer", 330, 4), new j70(TAG_JPEG_INTERCHANGE_FORMAT, 513, 4), new j70(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH, 514, 4), new j70(TAG_Y_CB_CR_COEFFICIENTS, 529, 5), new j70(TAG_Y_CB_CR_SUB_SAMPLING, 530, 3), new j70(TAG_Y_CB_CR_POSITIONING, 531, 3), new j70(TAG_REFERENCE_BLACK_WHITE, 532, 5), new j70(TAG_COPYRIGHT, 33432, 2), new j70("ExifIFDPointer", 34665, 4), new j70("GPSInfoIFDPointer", 34853, 4), new j70(TAG_DNG_VERSION, 50706, 1), new j70(50720, 3, 4, TAG_DEFAULT_CROP_SIZE)};
        X = new j70(TAG_STRIP_OFFSETS, 273, 3);
        Y = new j70[][]{j70VarArr, j70VarArr2, j70VarArr3, j70VarArr4, j70VarArr5, j70VarArr, new j70[]{new j70(TAG_ORF_THUMBNAIL_IMAGE, 256, 7), new j70("CameraSettingsIFDPointer", 8224, 4), new j70("ImageProcessingIFDPointer", 8256, 4)}, new j70[]{new j70(TAG_ORF_PREVIEW_IMAGE_START, Optimizer.OPTIMIZATION_STANDARD, 4), new j70(TAG_ORF_PREVIEW_IMAGE_LENGTH, 258, 4)}, new j70[]{new j70(TAG_ORF_ASPECT_FRAME, 4371, 3)}, new j70[]{new j70(TAG_COLOR_SPACE, 55, 3)}};
        Z = new j70[]{new j70("SubIFDPointer", 330, 4), new j70("ExifIFDPointer", 34665, 4), new j70("GPSInfoIFDPointer", 34853, 4), new j70("InteroperabilityIFDPointer", 40965, 4), new j70("CameraSettingsIFDPointer", 8224, 1), new j70("ImageProcessingIFDPointer", 8256, 1)};
        a0 = new HashMap[10];
        b0 = new HashMap[10];
        c0 = Collections.unmodifiableSet(new HashSet(Arrays.asList(TAG_F_NUMBER, TAG_DIGITAL_ZOOM_RATIO, TAG_EXPOSURE_TIME, TAG_SUBJECT_DISTANCE)));
        d0 = new HashMap();
        Charset charsetForName = Charset.forName("US-ASCII");
        e0 = charsetForName;
        f0 = "Exif\u0000\u0000".getBytes(charsetForName);
        g0 = "http://ns.adobe.com/xap/1.0/\u0000".getBytes(charsetForName);
        Locale locale = Locale.US;
        SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy:MM:dd HH:mm:ss", locale);
        S = simpleDateFormat;
        simpleDateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        SimpleDateFormat simpleDateFormat2 = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss", locale);
        T = simpleDateFormat2;
        simpleDateFormat2.setTimeZone(TimeZone.getTimeZone("UTC"));
        int i = 0;
        while (true) {
            j70[][] j70VarArr6 = Y;
            if (i >= j70VarArr6.length) {
                HashMap map = d0;
                j70[] j70VarArr7 = Z;
                map.put(Integer.valueOf(j70VarArr7[0].number), 5);
                map.put(Integer.valueOf(j70VarArr7[1].number), 1);
                map.put(Integer.valueOf(j70VarArr7[2].number), 2);
                map.put(Integer.valueOf(j70VarArr7[3].number), 3);
                map.put(Integer.valueOf(j70VarArr7[4].number), 7);
                map.put(Integer.valueOf(j70VarArr7[5].number), 8);
                h0 = Pattern.compile(".*[1-9].*");
                i0 = Pattern.compile("^(\\d{2}):(\\d{2}):(\\d{2})$");
                j0 = Pattern.compile("^(\\d{4}):(\\d{2}):(\\d{2})\\s(\\d{2}):(\\d{2}):(\\d{2})$");
                k0 = Pattern.compile("^(\\d{4})-(\\d{2})-(\\d{2})\\s(\\d{2}):(\\d{2}):(\\d{2})$");
                return;
            }
            a0[i] = new HashMap();
            b0[i] = new HashMap();
            for (j70 j70Var : j70VarArr6[i]) {
                a0[i].put(Integer.valueOf(j70Var.number), j70Var);
                b0[i].put(j70Var.name, j70Var);
            }
            i++;
        }
    }

    /* JADX WARN: Code duplicated, block: B:19:0x004f  */
    public ExifInterface(InputStream inputStream, int i) {
        j70[][] j70VarArr = Y;
        this.f = new HashMap[j70VarArr.length];
        this.g = new HashSet(j70VarArr.length);
        this.h = ByteOrder.BIG_ENDIAN;
        if (inputStream == null) {
            cs.h("inputStream cannot be null");
            throw null;
        }
        this.a = null;
        boolean z2 = i == 1;
        this.e = z2;
        if (z2) {
            this.c = null;
            this.b = null;
        } else if (inputStream instanceof AssetManager.AssetInputStream) {
            this.c = (AssetManager.AssetInputStream) inputStream;
            this.b = null;
        } else if (inputStream instanceof FileInputStream) {
            FileInputStream fileInputStream = (FileInputStream) inputStream;
            if (r(fileInputStream.getFD())) {
                this.c = null;
                this.b = fileInputStream.getFD();
            } else {
                this.c = null;
                this.b = null;
            }
        } else {
            this.c = null;
            this.b = null;
        }
        t(inputStream);
    }

    public static String b(double d) {
        long j = (long) d;
        double d2 = d - j;
        long j2 = (long) (d2 * 60.0d);
        return j + "/1," + j2 + "/1," + Math.round((d2 - (j2 / 60.0d)) * 3600.0d * 1.0E7d) + "/10000000";
    }

    public static double c(String str, String str2) {
        try {
            String[] strArrSplit = str.split(",", -1);
            String[] strArrSplit2 = strArrSplit[0].split("/", -1);
            double d = Double.parseDouble(strArrSplit2[0].trim()) / Double.parseDouble(strArrSplit2[1].trim());
            String[] strArrSplit3 = strArrSplit[1].split("/", -1);
            double d2 = Double.parseDouble(strArrSplit3[0].trim()) / Double.parseDouble(strArrSplit3[1].trim());
            String[] strArrSplit4 = strArrSplit[2].split("/", -1);
            double d3 = ((Double.parseDouble(strArrSplit4[0].trim()) / Double.parseDouble(strArrSplit4[1].trim())) / 3600.0d) + (d2 / 60.0d) + d;
            if (!str2.equals(LATITUDE_SOUTH) && !str2.equals(LONGITUDE_WEST)) {
                if (!str2.equals("N") && !str2.equals(LONGITUDE_EAST)) {
                    throw new IllegalArgumentException();
                }
                return d3;
            }
            return -d3;
        } catch (ArrayIndexOutOfBoundsException | NumberFormatException e) {
            throw new IllegalArgumentException(e);
        }
    }

    public static boolean isSupportedMimeType(String str) {
        if (str == null) {
            cs.h("mimeType shouldn't be null");
            return false;
        }
        String lowerCase = str.toLowerCase(Locale.ROOT);
        lowerCase.getClass();
        switch (lowerCase) {
            case "image/x-fuji-raf":
            case "image/x-samsung-srw":
            case "image/x-sony-arw":
            case "image/heic":
            case "image/heif":
            case "image/jpeg":
            case "image/webp":
            case "image/x-adobe-dng":
            case "image/x-panasonic-rw2":
            case "image/png":
            case "image/x-pentax-pef":
            case "image/x-olympus-orf":
            case "image/x-nikon-nef":
            case "image/x-nikon-nrw":
            case "image/x-canon-cr2":
                return true;
            default:
                return false;
        }
    }

    public static Pair o(String str) {
        if (str.contains(",")) {
            String[] strArrSplit = str.split(",", -1);
            Pair pairO = o(strArrSplit[0]);
            if (((Integer) pairO.first).intValue() == 2) {
                return pairO;
            }
            for (int i = 1; i < strArrSplit.length; i++) {
                Pair pairO2 = o(strArrSplit[i]);
                int iIntValue = (((Integer) pairO2.first).equals(pairO.first) || ((Integer) pairO2.second).equals(pairO.first)) ? ((Integer) pairO.first).intValue() : -1;
                int iIntValue2 = (((Integer) pairO.second).intValue() == -1 || !(((Integer) pairO2.first).equals(pairO.second) || ((Integer) pairO2.second).equals(pairO.second))) ? -1 : ((Integer) pairO.second).intValue();
                if (iIntValue == -1 && iIntValue2 == -1) {
                    return new Pair(2, -1);
                }
                if (iIntValue == -1) {
                    pairO = new Pair(Integer.valueOf(iIntValue2), -1);
                } else if (iIntValue2 == -1) {
                    pairO = new Pair(Integer.valueOf(iIntValue), -1);
                }
            }
            return pairO;
        }
        if (!str.contains("/")) {
            try {
                try {
                    long j = Long.parseLong(str);
                    if (j < 0 || j > 65535) {
                        return j < 0 ? new Pair(9, -1) : new Pair(4, -1);
                    }
                    return new Pair(3, 4);
                } catch (NumberFormatException unused) {
                    Double.parseDouble(str);
                    return new Pair(12, -1);
                }
            } catch (NumberFormatException unused2) {
                return new Pair(2, -1);
            }
        }
        String[] strArrSplit2 = str.split("/", -1);
        if (strArrSplit2.length == 2) {
            try {
                long j2 = (long) Double.parseDouble(strArrSplit2[0]);
                long j3 = (long) Double.parseDouble(strArrSplit2[1]);
                if (j2 >= 0 && j3 >= 0) {
                    if (j2 <= hv1.NodeLinkMask && j3 <= hv1.NodeLinkMask) {
                        return new Pair(10, 5);
                    }
                    return new Pair(5, -1);
                }
                return new Pair(10, -1);
            } catch (NumberFormatException unused3) {
            }
        }
        return new Pair(2, -1);
    }

    public static boolean r(FileDescriptor fileDescriptor) {
        try {
            Os.lseek(fileDescriptor, 0L, OsConstants.SEEK_CUR);
            return true;
        } catch (Exception unused) {
            if (!w) {
                return false;
            }
            Log.d("ExifInterface", "The file descriptor for the given input is not seekable");
            return false;
        }
    }

    public static Long u(String str, String str2, String str3) {
        long j;
        if (str != null && h0.matcher(str).matches()) {
            ParsePosition parsePosition = new ParsePosition(0);
            try {
                Date date = S.parse(str, parsePosition);
                if (date == null && (date = T.parse(str, parsePosition)) == null) {
                    return null;
                }
                long time = date.getTime();
                if (str3 != null) {
                    String strSubstring = str3.substring(0, 1);
                    int i = Integer.parseInt(str3.substring(1, 3));
                    int i2 = Integer.parseInt(str3.substring(4, 6));
                    if (("+".equals(strSubstring) || "-".equals(strSubstring)) && ":".equals(str3.substring(3, 4)) && i <= 14) {
                        time += (long) (((i * 60) + i2) * 60000 * ("-".equals(strSubstring) ? 1 : -1));
                    }
                }
                if (str2 != null) {
                    try {
                        int iMin = Math.min(str2.length(), 3);
                        j = Long.parseLong(str2.substring(0, iMin));
                        while (iMin < 3) {
                            j *= 10;
                            iMin++;
                        }
                    } catch (NumberFormatException unused) {
                        j = 0;
                    }
                    time += j;
                }
                return Long.valueOf(time);
            } catch (IllegalArgumentException unused2) {
            }
        }
        return null;
    }

    public static ByteOrder x(b bVar) throws IOException {
        short s = bVar.readShort();
        boolean z2 = w;
        if (s == 18761) {
            if (z2) {
                Log.d("ExifInterface", "readExifSegment: Byte Align II");
            }
            return ByteOrder.LITTLE_ENDIAN;
        }
        if (s != 19789) {
            v20.g(Integer.toHexString(s), "Invalid byte order: ");
            return null;
        }
        if (z2) {
            Log.d("ExifInterface", "readExifSegment: Byte Align MM");
        }
        return ByteOrder.BIG_ENDIAN;
    }

    public final void A(String str) {
        for (int i = 0; i < Y.length; i++) {
            this.f[i].remove(str);
        }
    }

    public final void B(int i, String str, String str2) {
        HashMap[] mapArr = this.f;
        if (mapArr[i].isEmpty() || mapArr[i].get(str) == null) {
            return;
        }
        HashMap map = mapArr[i];
        map.put(str2, (i70) map.get(str));
        mapArr[i].remove(str);
    }

    public final void C(BufferedInputStream bufferedInputStream, BufferedOutputStream bufferedOutputStream) throws IOException {
        byte[] bArr;
        if (w) {
            Log.d("ExifInterface", "saveJpegAttributes starting with (inputStream: " + bufferedInputStream + ", outputStream: " + bufferedOutputStream + ")");
        }
        b bVar = new b(bufferedInputStream);
        h70 h70Var = new h70(bufferedOutputStream, ByteOrder.BIG_ENDIAN);
        if (bVar.readByte() != -1) {
            gi0.l("Invalid marker");
            return;
        }
        h70Var.a(-1);
        if (bVar.readByte() != -40) {
            gi0.l("Invalid marker");
            return;
        }
        h70Var.a(-40);
        h70Var.a(-1);
        h70Var.a(-31);
        this.p = J(h70Var);
        i70 i70Var = this.u;
        byte[] bArr2 = g0;
        if (i70Var != null) {
            h70Var.write(-1);
            h70Var.a(-31);
            h70Var.m(bArr2.length + 2 + this.u.bytes.length);
            h70Var.write(bArr2);
            h70Var.write(this.u.bytes);
            this.v = true;
        }
        byte[] bArr3 = new byte[4096];
        while (bVar.readByte() == -1) {
            byte b = bVar.readByte();
            if (b == -39 || b == -38) {
                h70Var.a(-1);
                h70Var.a(b);
                b43.j(bVar, h70Var);
                return;
            }
            if (b != -31) {
                h70Var.a(-1);
                h70Var.a(b);
                int unsignedShort = bVar.readUnsignedShort();
                h70Var.m(unsignedShort);
                int i = unsignedShort - 2;
                if (i < 0) {
                    gi0.l("Invalid length");
                    return;
                }
                while (i > 0) {
                    int i2 = bVar.read(bArr3, 0, Math.min(i, 4096));
                    if (i2 < 0) {
                        break;
                    }
                    h70Var.write(bArr3, 0, i2);
                    i -= i2;
                }
            } else {
                int unsignedShort2 = bVar.readUnsignedShort();
                int length = unsignedShort2 - 2;
                if (length < 0) {
                    gi0.l("Invalid length");
                    return;
                }
                int length2 = bArr2.length;
                byte[] bArr4 = f0;
                if (length >= length2) {
                    bArr = new byte[bArr2.length];
                } else {
                    bArr = length >= bArr4.length ? new byte[bArr4.length] : null;
                }
                if (bArr != null) {
                    bVar.readFully(bArr);
                    if (b43.y(bArr, bArr4) || b43.y(bArr, bArr2)) {
                        bVar.a(length - bArr.length);
                    }
                }
                h70Var.a(-1);
                h70Var.a(b);
                h70Var.m(unsignedShort2);
                if (bArr != null) {
                    length -= bArr.length;
                    h70Var.write(bArr);
                }
                while (length > 0) {
                    int i3 = bVar.read(bArr3, 0, Math.min(length, 4096));
                    if (i3 < 0) {
                        break;
                    }
                    h70Var.write(bArr3, 0, i3);
                    length -= i3;
                }
            }
        }
        gi0.l("Invalid marker");
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0043 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:19:0x0066  */
    /* JADX WARN: Code duplicated, block: B:28:0x007c A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:32:0x008d  */
    /* JADX WARN: Code duplicated, block: B:38:0x00a6  */
    /* JADX WARN: Code duplicated, block: B:40:0x00ad  */
    /* JADX WARN: Code duplicated, block: B:42:0x0077 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:43:0x006e A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:46:0x0057 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:47:0x0088 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:49:0x00ba A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:50:0x00a2 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:52:0x00ba A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:53:0x0092 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:58:0x0041 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:25:0x0075 -> B:10:0x0041). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions count limit reached at block B:10:0x0041
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    public final void D(java.io.BufferedInputStream r9, java.io.BufferedOutputStream r10) {
        /*
            r8 = this;
            boolean r0 = androidx.exifinterface.media.ExifInterface.w
            if (r0 == 0) goto L24
            java.lang.StringBuilder r0 = new java.lang.StringBuilder
            java.lang.String r1 = "savePngAttributes starting with (inputStream: "
            r0.<init>(r1)
            r0.append(r9)
            java.lang.String r1 = ", outputStream: "
            r0.append(r1)
            r0.append(r10)
            java.lang.String r1 = ")"
            r0.append(r1)
            java.lang.String r0 = r0.toString()
            java.lang.String r1 = "ExifInterface"
            android.util.Log.d(r1, r0)
        L24:
            androidx.exifinterface.media.b r0 = new androidx.exifinterface.media.b
            r0.<init>(r9)
            h70 r9 = new h70
            java.nio.ByteOrder r1 = java.nio.ByteOrder.BIG_ENDIAN
            r9.<init>(r10, r1)
            byte[] r10 = androidx.exifinterface.media.ExifInterface.H
            int r10 = r10.length
            defpackage.b43.i(r0, r9, r10)
            i70 r10 = r8.u
            r1 = 1
            r2 = 0
            if (r10 != 0) goto L40
            boolean r10 = r8.v
            if (r10 == 0) goto L75
        L40:
            r10 = r1
        L41:
            if (r1 != 0) goto L4a
            if (r10 == 0) goto L46
            goto L4a
        L46:
            defpackage.b43.j(r0, r9)
            return
        L4a:
            int r3 = r0.readInt()
            int r4 = r0.readInt()
            r5 = 1229472850(0x49484452, float:820293.1)
            if (r4 != r5) goto L77
            r9.c(r3)
            r9.c(r4)
            int r3 = r3 + 4
            defpackage.b43.i(r0, r9, r3)
            int r3 = r8.p
            if (r3 != 0) goto L6a
            r8.K(r9)
            r1 = r2
        L6a:
            i70 r3 = r8.u
            if (r3 == 0) goto L41
            boolean r3 = r8.v
            if (r3 != 0) goto L41
            r8.L(r9)
        L75:
            r10 = r2
            goto L41
        L77:
            r5 = 1700284774(0x65584966, float:6.383657E22)
            if (r4 != r5) goto L88
            if (r1 == 0) goto L88
            r8.K(r9)
            int r3 = r3 + 4
            r0.a(r3)
            r1 = r2
            goto L41
        L88:
            r5 = 1767135348(0x69545874, float:1.6044374E25)
            if (r4 != r5) goto Lba
            byte[] r5 = androidx.exifinterface.media.ExifInterface.I
            int r6 = r5.length
            if (r3 < r6) goto Lba
            int r6 = r5.length
            byte[] r7 = new byte[r6]
            r0.readFully(r7)
            int r6 = r3 - r6
            int r6 = r6 + 4
            boolean r5 = java.util.Arrays.equals(r7, r5)
            if (r5 == 0) goto Lad
            i70 r10 = r8.u
            if (r10 == 0) goto La9
            r8.L(r9)
        La9:
            r0.a(r6)
            goto L75
        Lad:
            r9.c(r3)
            r9.c(r4)
            r9.write(r7)
            defpackage.b43.i(r0, r9, r6)
            goto L41
        Lba:
            r9.c(r3)
            r9.c(r4)
            int r3 = r3 + 4
            defpackage.b43.i(r0, r9, r3)
            goto L41
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.exifinterface.media.ExifInterface.D(java.io.BufferedInputStream, java.io.BufferedOutputStream):void");
    }

    /*  JADX ERROR: Type inference failed
        jadx.core.utils.exceptions.JadxOverflowException: Type inference error: updates count limit reached with updateSeq = 6941. Try increasing type updates limit count.
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:79)
        */
    public final void E(java.io.BufferedInputStream r23, java.io.BufferedOutputStream r24) {
        /*
            Method dump skipped, instruction units count: 694
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.exifinterface.media.ExifInterface.E(java.io.BufferedInputStream, java.io.BufferedOutputStream):void");
    }

    public final void F(b bVar) throws Throwable {
        String str;
        i70 i70Var;
        int i;
        HashMap map = this.f[4];
        i70 i70Var2 = (i70) map.get(TAG_COMPRESSION);
        if (i70Var2 == null) {
            this.o = 6;
            p(bVar, map);
            return;
        }
        int i2 = i70Var2.i(this.h);
        this.o = i2;
        int i3 = 1;
        if (i2 != 1) {
            if (i2 == 6) {
                p(bVar, map);
                return;
            } else if (i2 != 7) {
                return;
            }
        }
        i70 i70Var3 = (i70) map.get(TAG_BITS_PER_SAMPLE);
        String str2 = "ExifInterface";
        if (i70Var3 != null) {
            int[] iArr = (int[]) i70Var3.k(this.h);
            int[] iArr2 = BITS_PER_SAMPLE_RGB;
            if (Arrays.equals(iArr2, iArr) || (this.d == 3 && (i70Var = (i70) map.get(TAG_PHOTOMETRIC_INTERPRETATION)) != null && (((i = i70Var.i(this.h)) == 1 && Arrays.equals(iArr, BITS_PER_SAMPLE_GREYSCALE_2)) || (i == 6 && Arrays.equals(iArr, iArr2))))) {
                i70 i70Var4 = (i70) map.get(TAG_STRIP_OFFSETS);
                i70 i70Var5 = (i70) map.get(TAG_STRIP_BYTE_COUNTS);
                if (i70Var4 == null || i70Var5 == null) {
                    return;
                }
                long[] jArrH = b43.h(i70Var4.k(this.h));
                long[] jArrH2 = b43.h(i70Var5.k(this.h));
                if (jArrH == null || jArrH.length == 0) {
                    Log.w("ExifInterface", "stripOffsets should not be null or have zero length.");
                    return;
                }
                if (jArrH2 == null || jArrH2.length == 0) {
                    Log.w("ExifInterface", "stripByteCounts should not be null or have zero length.");
                    return;
                }
                if (jArrH.length != jArrH2.length) {
                    Log.w("ExifInterface", "stripOffsets and stripByteCounts should have same length.");
                    return;
                }
                long j = 0;
                for (long j2 : jArrH2) {
                    j += j2;
                }
                int i4 = (int) j;
                byte[] bArr = new byte[i4];
                this.k = true;
                this.j = true;
                this.i = true;
                int i5 = 0;
                int i6 = 0;
                int i7 = 0;
                while (i5 < jArrH.length) {
                    int i8 = (int) jArrH[i5];
                    int i9 = (int) jArrH2[i5];
                    if (i5 < jArrH.length - i3) {
                        str = str2;
                        if (i8 + i9 != jArrH[i5 + 1]) {
                            this.k = false;
                        }
                    } else {
                        str = str2;
                    }
                    int i10 = i8 - i6;
                    if (i10 < 0) {
                        Log.d(str, "Invalid strip offset value");
                        return;
                    }
                    String str3 = str;
                    try {
                        bVar.a(i10);
                        int i11 = i6 + i10;
                        byte[] bArr2 = new byte[i9];
                        try {
                            bVar.readFully(bArr2);
                            i6 = i11 + i9;
                            System.arraycopy(bArr2, 0, bArr, i7, i9);
                            i7 += i9;
                            i5++;
                            str2 = str3;
                            i3 = 1;
                        } catch (EOFException unused) {
                            Log.d(str3, "Failed to read " + i9 + " bytes.");
                            return;
                        }
                    } catch (EOFException unused2) {
                        Log.d(str3, "Failed to skip " + i10 + " bytes.");
                        return;
                    }
                }
                this.n = bArr;
                if (this.k) {
                    this.l = (int) jArrH[0];
                    this.m = i4;
                    return;
                }
                return;
            }
        }
        if (w) {
            Log.d("ExifInterface", "Unsupported data type value");
        }
    }

    public final void G(int i, int i2) throws Throwable {
        HashMap[] mapArr = this.f;
        boolean zIsEmpty = mapArr[i].isEmpty();
        boolean z2 = w;
        if (zIsEmpty || mapArr[i2].isEmpty()) {
            if (z2) {
                Log.d("ExifInterface", "Cannot perform swap since only one image data exists");
                return;
            }
            return;
        }
        i70 i70Var = (i70) mapArr[i].get(TAG_IMAGE_LENGTH);
        i70 i70Var2 = (i70) mapArr[i].get(TAG_IMAGE_WIDTH);
        i70 i70Var3 = (i70) mapArr[i2].get(TAG_IMAGE_LENGTH);
        i70 i70Var4 = (i70) mapArr[i2].get(TAG_IMAGE_WIDTH);
        if (i70Var == null || i70Var2 == null) {
            if (z2) {
                Log.d("ExifInterface", "First image does not contain valid size information");
                return;
            }
            return;
        }
        if (i70Var3 == null || i70Var4 == null) {
            if (z2) {
                Log.d("ExifInterface", "Second image does not contain valid size information");
                return;
            }
            return;
        }
        int i3 = i70Var.i(this.h);
        int i4 = i70Var2.i(this.h);
        int i5 = i70Var3.i(this.h);
        int i6 = i70Var4.i(this.h);
        if (i3 >= i5 || i4 >= i6) {
            return;
        }
        HashMap map = mapArr[i];
        mapArr[i] = mapArr[i2];
        mapArr[i2] = map;
    }

    public final void H(l70 l70Var, int i) throws Throwable {
        i70 i70VarF;
        i70 i70VarF2;
        HashMap[] mapArr = this.f;
        i70 i70Var = (i70) mapArr[i].get(TAG_DEFAULT_CROP_SIZE);
        i70 i70Var2 = (i70) mapArr[i].get(TAG_RW2_SENSOR_TOP_BORDER);
        i70 i70Var3 = (i70) mapArr[i].get(TAG_RW2_SENSOR_LEFT_BORDER);
        i70 i70Var4 = (i70) mapArr[i].get(TAG_RW2_SENSOR_BOTTOM_BORDER);
        i70 i70Var5 = (i70) mapArr[i].get(TAG_RW2_SENSOR_RIGHT_BORDER);
        if (i70Var != null) {
            int i2 = i70Var.format;
            ByteOrder byteOrder = this.h;
            if (i2 == 5) {
                k70[] k70VarArr = (k70[]) i70Var.k(byteOrder);
                if (k70VarArr == null || k70VarArr.length != 2) {
                    Log.w("ExifInterface", "Invalid crop size values. cropSize=" + Arrays.toString(k70VarArr));
                    return;
                } else {
                    i70VarF = i70.e(new k70[]{k70VarArr[0]}, this.h);
                    i70VarF2 = i70.e(new k70[]{k70VarArr[1]}, this.h);
                }
            } else {
                int[] iArr = (int[]) i70Var.k(byteOrder);
                if (iArr == null || iArr.length != 2) {
                    Log.w("ExifInterface", "Invalid crop size values. cropSize=" + Arrays.toString(iArr));
                    return;
                }
                i70VarF = i70.f(iArr[0], this.h);
                i70VarF2 = i70.f(iArr[1], this.h);
            }
            mapArr[i].put(TAG_IMAGE_WIDTH, i70VarF);
            mapArr[i].put(TAG_IMAGE_LENGTH, i70VarF2);
            return;
        }
        if (i70Var2 != null && i70Var3 != null && i70Var4 != null && i70Var5 != null) {
            int i3 = i70Var2.i(this.h);
            int i4 = i70Var4.i(this.h);
            int i5 = i70Var5.i(this.h);
            int i6 = i70Var3.i(this.h);
            if (i4 <= i3 || i5 <= i6) {
                return;
            }
            i70 i70VarF3 = i70.f(i4 - i3, this.h);
            i70 i70VarF4 = i70.f(i5 - i6, this.h);
            mapArr[i].put(TAG_IMAGE_LENGTH, i70VarF3);
            mapArr[i].put(TAG_IMAGE_WIDTH, i70VarF4);
            return;
        }
        i70 i70Var6 = (i70) mapArr[i].get(TAG_IMAGE_LENGTH);
        i70 i70Var7 = (i70) mapArr[i].get(TAG_IMAGE_WIDTH);
        if (i70Var6 == null || i70Var7 == null) {
            i70 i70Var8 = (i70) mapArr[i].get(TAG_JPEG_INTERCHANGE_FORMAT);
            i70 i70Var9 = (i70) mapArr[i].get(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH);
            if (i70Var8 == null || i70Var9 == null) {
                return;
            }
            int i7 = i70Var8.i(this.h);
            int i8 = i70Var8.i(this.h);
            l70Var.c(i7);
            byte[] bArr = new byte[i8];
            l70Var.readFully(bArr);
            f(new b(bArr), i7, i);
        }
    }

    public final void I() throws Throwable {
        G(0, 5);
        G(0, 4);
        G(5, 4);
        HashMap[] mapArr = this.f;
        i70 i70Var = (i70) mapArr[1].get(TAG_PIXEL_X_DIMENSION);
        i70 i70Var2 = (i70) mapArr[1].get(TAG_PIXEL_Y_DIMENSION);
        if (i70Var != null && i70Var2 != null) {
            mapArr[0].put(TAG_IMAGE_WIDTH, i70Var);
            mapArr[0].put(TAG_IMAGE_LENGTH, i70Var2);
        }
        if (mapArr[4].isEmpty() && s(mapArr[5])) {
            mapArr[4] = mapArr[5];
            mapArr[5] = new HashMap();
        }
        if (!s(mapArr[4])) {
            Log.d("ExifInterface", "No image meets the size requirements of a thumbnail image.");
        }
        B(0, TAG_THUMBNAIL_ORIENTATION, TAG_ORIENTATION);
        B(0, TAG_THUMBNAIL_IMAGE_LENGTH, TAG_IMAGE_LENGTH);
        B(0, TAG_THUMBNAIL_IMAGE_WIDTH, TAG_IMAGE_WIDTH);
        B(5, TAG_THUMBNAIL_ORIENTATION, TAG_ORIENTATION);
        B(5, TAG_THUMBNAIL_IMAGE_LENGTH, TAG_IMAGE_LENGTH);
        B(5, TAG_THUMBNAIL_IMAGE_WIDTH, TAG_IMAGE_WIDTH);
        B(4, TAG_ORIENTATION, TAG_THUMBNAIL_ORIENTATION);
        B(4, TAG_IMAGE_LENGTH, TAG_THUMBNAIL_IMAGE_LENGTH);
        B(4, TAG_IMAGE_WIDTH, TAG_THUMBNAIL_IMAGE_WIDTH);
    }

    public final int J(h70 h70Var) throws IOException {
        HashMap[] mapArr;
        int i;
        int[] iArr;
        int i2;
        int i3;
        j70[][] j70VarArr = Y;
        int[] iArr2 = new int[j70VarArr.length];
        int[] iArr3 = new int[j70VarArr.length];
        j70[] j70VarArr2 = Z;
        for (j70 j70Var : j70VarArr2) {
            A(j70Var.name);
        }
        if (this.i) {
            if (this.j) {
                A(TAG_STRIP_OFFSETS);
                A(TAG_STRIP_BYTE_COUNTS);
            } else {
                A(TAG_JPEG_INTERCHANGE_FORMAT);
                A(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH);
            }
        }
        int i4 = 0;
        while (true) {
            int length = j70VarArr.length;
            mapArr = this.f;
            if (i4 >= length) {
                break;
            }
            Iterator it = mapArr[i4].entrySet().iterator();
            while (it.hasNext()) {
                if (((Map.Entry) it.next()).getValue() == null) {
                    it.remove();
                }
            }
            i4++;
        }
        if (mapArr[1].isEmpty()) {
            i = 1;
        } else {
            i = 1;
            mapArr[0].put(j70VarArr2[1].name, i70.c(0L, this.h));
        }
        if (!mapArr[2].isEmpty()) {
            mapArr[r7].put(j70VarArr2[2].name, i70.c(0L, this.h));
        }
        if (!mapArr[3].isEmpty()) {
            mapArr[i].put(j70VarArr2[3].name, i70.c(0L, this.h));
        }
        int i5 = 4;
        if (this.i) {
            if (this.j) {
                mapArr[4].put(TAG_STRIP_OFFSETS, i70.f(0, this.h));
                mapArr[4].put(TAG_STRIP_BYTE_COUNTS, i70.f(this.m, this.h));
            } else {
                mapArr[4].put(TAG_JPEG_INTERCHANGE_FORMAT, i70.c(0L, this.h));
                mapArr[4].put(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH, i70.c(this.m, this.h));
            }
        }
        int i6 = 0;
        while (true) {
            int length2 = j70VarArr.length;
            iArr = V;
            if (i6 >= length2) {
                break;
            }
            Iterator it2 = mapArr[i6].entrySet().iterator();
            int i7 = 0;
            while (it2.hasNext()) {
                i70 i70Var = (i70) ((Map.Entry) it2.next()).getValue();
                i70Var.getClass();
                int i8 = iArr[i70Var.format] * i70Var.numberOfComponents;
                if (i8 > 4) {
                    i7 += i8;
                }
            }
            iArr3[i6] = iArr3[i6] + i7;
            i6++;
        }
        int size = 8;
        for (int i9 = 0; i9 < j70VarArr.length; i9++) {
            if (!mapArr[i9].isEmpty()) {
                iArr2[i9] = size;
                size = (mapArr[i9].size() * 12) + 6 + iArr3[i9] + size;
            }
        }
        if (this.i) {
            if (this.j) {
                mapArr[4].put(TAG_STRIP_OFFSETS, i70.f(size, this.h));
            } else {
                mapArr[4].put(TAG_JPEG_INTERCHANGE_FORMAT, i70.c(size, this.h));
            }
            this.l = size;
            size += this.m;
        }
        if (this.d == 4) {
            size += 8;
        }
        if (w) {
            int i10 = 0;
            while (i10 < j70VarArr.length) {
                Integer numValueOf = Integer.valueOf(i10);
                Integer numValueOf2 = Integer.valueOf(iArr2[i10]);
                Integer numValueOf3 = Integer.valueOf(mapArr[i10].size());
                Integer numValueOf4 = Integer.valueOf(iArr3[i10]);
                Integer numValueOf5 = Integer.valueOf(size);
                int i11 = i5;
                Object[] objArr = new Object[5];
                objArr[0] = numValueOf;
                objArr[i] = numValueOf2;
                objArr[2] = numValueOf3;
                objArr[3] = numValueOf4;
                objArr[i11] = numValueOf5;
                Log.d("ExifInterface", String.format("index: %d, offsets: %d, tag count: %d, data sizes: %d, total size: %d", objArr));
                i10++;
                i5 = i11;
            }
        }
        int i12 = i5;
        if (!mapArr[i].isEmpty()) {
            mapArr[0].put(j70VarArr2[i].name, i70.c(iArr2[i], this.h));
        }
        if (!mapArr[r6].isEmpty()) {
            mapArr[0].put(j70VarArr2[r6].name, i70.c(iArr2[r6], this.h));
        }
        if (!mapArr[r6].isEmpty()) {
            mapArr[i].put(j70VarArr2[r6].name, i70.c(iArr2[r6], this.h));
        }
        int i13 = this.d;
        if (i13 == i12) {
            if (size > 65535) {
                my1.k(b2.k(size, "Size of exif data (", " bytes) exceeds the max size of a JPEG APP1 segment (65536 bytes)"));
                return 0;
            }
            h70Var.m(size);
            h70Var.write(f0);
        } else if (i13 == 13) {
            h70Var.c(size);
            h70Var.c(1700284774);
        } else if (i13 == 14) {
            h70Var.write(L);
            h70Var.c(size);
        }
        int size2 = h70Var.a.size();
        h70Var.i(this.h == ByteOrder.BIG_ENDIAN ? (short) 19789 : (short) 18761);
        h70Var.b = this.h;
        h70Var.m(42);
        h70Var.l(8L);
        int i14 = 0;
        while (i14 < j70VarArr.length) {
            if (mapArr[i14].isEmpty()) {
                i2 = size;
            } else {
                h70Var.m(mapArr[i14].size());
                int size3 = (mapArr[i14].size() * 12) + iArr2[i14] + 2 + 4;
                for (Map.Entry entry : mapArr[i14].entrySet()) {
                    int i15 = ((j70) b0[i14].get(entry.getKey())).number;
                    i70 i70Var2 = (i70) entry.getValue();
                    i70Var2.getClass();
                    int i16 = iArr[i70Var2.format] * i70Var2.numberOfComponents;
                    h70Var.m(i15);
                    h70Var.m(i70Var2.format);
                    h70Var.c(i70Var2.numberOfComponents);
                    if (i16 > 4) {
                        i3 = size;
                        h70Var.l(size3);
                        size3 += i16;
                    } else {
                        i3 = size;
                        h70Var.write(i70Var2.bytes);
                        if (i16 < 4) {
                            while (i16 < 4) {
                                h70Var.a(0);
                                i16++;
                            }
                        }
                    }
                    size = i3;
                }
                i2 = size;
                if (i14 != 0 || mapArr[4].isEmpty()) {
                    h70Var.l(0L);
                } else {
                    h70Var.l(iArr2[4]);
                }
                Iterator it3 = mapArr[i14].entrySet().iterator();
                while (it3.hasNext()) {
                    byte[] bArr = ((i70) ((Map.Entry) it3.next()).getValue()).bytes;
                    if (bArr.length > 4) {
                        h70Var.write(bArr, 0, bArr.length);
                    }
                }
            }
            i14++;
            size = i2;
        }
        int i17 = size;
        if (this.i) {
            h70Var.write(getThumbnailBytes());
        }
        if (this.d == 14 && i17 % 2 == i) {
            h70Var.a(0);
        }
        h70Var.b = ByteOrder.BIG_ENDIAN;
        return size2;
    }

    public final void K(h70 h70Var) throws IOException {
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        this.p = h70Var.a.size() + J(new h70(byteArrayOutputStream, ByteOrder.BIG_ENDIAN));
        byte[] byteArray = byteArrayOutputStream.toByteArray();
        h70Var.write(byteArray);
        CRC32 crc32 = new CRC32();
        crc32.update(byteArray, 4, byteArray.length - 4);
        h70Var.c((int) crc32.getValue());
    }

    public final void L(h70 h70Var) throws IOException {
        h70Var.c(this.u.bytes.length + 22);
        CRC32 crc32 = new CRC32();
        h70Var.c(1767135348);
        crc32.update(105);
        crc32.update(26964);
        crc32.update(6902872);
        crc32.update(1767135348);
        byte[] bArr = I;
        h70Var.write(bArr);
        crc32.update(bArr);
        h70Var.write(this.u.bytes);
        crc32.update(this.u.bytes);
        h70Var.c((int) crc32.getValue());
        this.v = true;
    }

    public final void a() {
        String attribute = getAttribute(TAG_DATETIME_ORIGINAL);
        HashMap[] mapArr = this.f;
        if (attribute != null && getAttribute(TAG_DATETIME) == null) {
            mapArr[0].put(TAG_DATETIME, i70.b(attribute));
        }
        if (getAttribute(TAG_IMAGE_WIDTH) == null) {
            mapArr[0].put(TAG_IMAGE_WIDTH, i70.c(0L, this.h));
        }
        if (getAttribute(TAG_IMAGE_LENGTH) == null) {
            mapArr[0].put(TAG_IMAGE_LENGTH, i70.c(0L, this.h));
        }
        if (getAttribute(TAG_ORIENTATION) == null) {
            mapArr[0].put(TAG_ORIENTATION, i70.c(0L, this.h));
        }
        if (getAttribute(TAG_LIGHT_SOURCE) == null) {
            mapArr[1].put(TAG_LIGHT_SOURCE, i70.c(0L, this.h));
        }
    }

    public final i70 d(String str) {
        i70 i70Var;
        int i;
        i70 i70Var2;
        if (str == null) {
            cs.h("tag shouldn't be null");
            return null;
        }
        if (TAG_ISO_SPEED_RATINGS.equals(str)) {
            if (w) {
                Log.d("ExifInterface", "getExifAttribute: Replacing TAG_ISO_SPEED_RATINGS with TAG_PHOTOGRAPHIC_SENSITIVITY.");
            }
            str = TAG_PHOTOGRAPHIC_SENSITIVITY;
        }
        if (TAG_XMP.equals(str) && (i = this.d) != 4 && ((i == 9 || i == 15 || i == 12 || i == 13) && (i70Var2 = this.u) != null)) {
            return i70Var2;
        }
        for (int i2 = 0; i2 < Y.length; i2++) {
            i70 i70Var3 = (i70) this.f[i2].get(str);
            if (i70Var3 != null) {
                return i70Var3;
            }
        }
        if (!TAG_XMP.equals(str) || (i70Var = this.u) == null) {
            return null;
        }
        return i70Var;
    }

    public final void e(l70 l70Var, int i) {
        String strExtractMetadata;
        String strExtractMetadata2;
        String strExtractMetadata3;
        int i2;
        int i3 = Build.VERSION.SDK_INT;
        if (i3 < 28) {
            gi0.i("Reading EXIF from HEIC files is supported from SDK 28 and above");
            return;
        }
        if (i == 15 && i3 < 31) {
            gi0.i("Reading EXIF from AVIF files is supported from SDK 31 and above");
            return;
        }
        MediaMetadataRetriever mediaMetadataRetriever = new MediaMetadataRetriever();
        try {
            try {
                mediaMetadataRetriever.setDataSource(new a(l70Var));
                String strExtractMetadata4 = mediaMetadataRetriever.extractMetadata(33);
                String strExtractMetadata5 = mediaMetadataRetriever.extractMetadata(34);
                String strExtractMetadata6 = mediaMetadataRetriever.extractMetadata(26);
                String strExtractMetadata7 = mediaMetadataRetriever.extractMetadata(17);
                if ("yes".equals(strExtractMetadata6)) {
                    strExtractMetadata = mediaMetadataRetriever.extractMetadata(29);
                    strExtractMetadata3 = mediaMetadataRetriever.extractMetadata(30);
                    strExtractMetadata2 = mediaMetadataRetriever.extractMetadata(31);
                } else if ("yes".equals(strExtractMetadata7)) {
                    strExtractMetadata = mediaMetadataRetriever.extractMetadata(18);
                    strExtractMetadata3 = mediaMetadataRetriever.extractMetadata(19);
                    strExtractMetadata2 = mediaMetadataRetriever.extractMetadata(24);
                } else {
                    strExtractMetadata = null;
                    strExtractMetadata2 = null;
                    strExtractMetadata3 = null;
                }
                HashMap[] mapArr = this.f;
                if (strExtractMetadata != null) {
                    mapArr[0].put(TAG_IMAGE_WIDTH, i70.f(Integer.parseInt(strExtractMetadata), this.h));
                }
                if (strExtractMetadata3 != null) {
                    mapArr[0].put(TAG_IMAGE_LENGTH, i70.f(Integer.parseInt(strExtractMetadata3), this.h));
                }
                if (strExtractMetadata2 != null) {
                    int i4 = Integer.parseInt(strExtractMetadata2);
                    if (i4 == 90) {
                        i2 = 6;
                    } else if (i4 != 180) {
                        i2 = i4 != 270 ? 1 : 8;
                    } else {
                        i2 = 3;
                    }
                    mapArr[0].put(TAG_ORIENTATION, i70.f(i2, this.h));
                }
                if (strExtractMetadata4 != null && strExtractMetadata5 != null) {
                    int i5 = Integer.parseInt(strExtractMetadata4);
                    int i6 = Integer.parseInt(strExtractMetadata5);
                    if (i6 <= 6) {
                        throw new IOException("Invalid exif length");
                    }
                    l70Var.c(i5);
                    byte[] bArr = new byte[6];
                    l70Var.readFully(bArr);
                    int i7 = i5 + 6;
                    int i8 = i6 - 6;
                    if (!Arrays.equals(bArr, f0)) {
                        throw new IOException("Invalid identifier");
                    }
                    byte[] bArr2 = new byte[i8];
                    l70Var.readFully(bArr2);
                    this.p = i7;
                    y(0, bArr2);
                }
                String strExtractMetadata8 = mediaMetadataRetriever.extractMetadata(41);
                String strExtractMetadata9 = mediaMetadataRetriever.extractMetadata(42);
                if (strExtractMetadata8 != null && strExtractMetadata9 != null) {
                    int i9 = Integer.parseInt(strExtractMetadata8);
                    int i10 = Integer.parseInt(strExtractMetadata9);
                    long j = i9;
                    l70Var.c(j);
                    byte[] bArr3 = new byte[i10];
                    l70Var.readFully(bArr3);
                    this.u = new i70(j, bArr3, 1, i10);
                    this.v = true;
                }
                if (w) {
                    Log.d("ExifInterface", "Heif meta: " + strExtractMetadata + "x" + strExtractMetadata3 + ", rotation " + strExtractMetadata2);
                }
                try {
                    mediaMetadataRetriever.release();
                } catch (IOException unused) {
                }
            } catch (RuntimeException e) {
                throw new UnsupportedOperationException("Failed to read EXIF from HEIF file. Given stream is either malformed or unsupported.", e);
            }
        } catch (Throwable th) {
            try {
                mediaMetadataRetriever.release();
            } catch (IOException unused2) {
            }
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:34:0x00ab A[FALL_THROUGH] */
    /* JADX WARN: Code duplicated, block: B:36:0x00b2  */
    /* JADX WARN: Code duplicated, block: B:37:0x00b5  */
    /* JADX WARN: Code duplicated, block: B:40:0x00c9  */
    /* JADX WARN: Code duplicated, block: B:41:0x00cc  */
    /* JADX WARN: Code duplicated, block: B:56:0x014d A[LOOP:0: B:10:0x0033->B:56:0x014d, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:73:0x0154 A[SYNTHETIC] */
    /* JADX WARN: Failed to find 'out' block for switch in B:29:0x009d. Please report as an issue. */
    /* JADX WARN: Failed to find 'out' block for switch in B:30:0x00a0. Please report as an issue. */
    /* JADX WARN: Failed to find 'out' block for switch in B:31:0x00a3. Please report as an issue. */
    /*  JADX ERROR: UnsupportedOperationException in pass: RegionMakerVisitor
        java.lang.UnsupportedOperationException
        	at java.base/java.util.Collections$UnmodifiableCollection.add(Unknown Source)
        	at jadx.core.dex.visitors.regions.maker.SwitchRegionMaker$1.leaveRegion(SwitchRegionMaker.java:419)
        	at jadx.core.dex.visitors.regions.DepthRegionTraversal.traverseInternal(DepthRegionTraversal.java:91)
        	at jadx.core.dex.visitors.regions.DepthRegionTraversal.traverse(DepthRegionTraversal.java:31)
        	at jadx.core.dex.visitors.regions.maker.SwitchRegionMaker.insertBreaksForCase(SwitchRegionMaker.java:399)
        	at jadx.core.dex.visitors.regions.maker.SwitchRegionMaker.insertBreaks(SwitchRegionMaker.java:89)
        	at jadx.core.dex.visitors.regions.PostProcessRegions.leaveRegion(PostProcessRegions.java:31)
        	at jadx.core.dex.visitors.regions.DepthRegionTraversal.traverseInternal(DepthRegionTraversal.java:91)
        	at jadx.core.dex.visitors.regions.DepthRegionTraversal.traverse(DepthRegionTraversal.java:27)
        	at jadx.core.dex.visitors.regions.PostProcessRegions.process(PostProcessRegions.java:21)
        	at jadx.core.dex.visitors.regions.RegionMakerVisitor.visit(RegionMakerVisitor.java:31)
        */
    public final void f(androidx.exifinterface.media.b r22, int r23, int r24) throws java.lang.Throwable {
        /*
            Method dump skipped, instruction units count: 428
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.exifinterface.media.ExifInterface.f(androidx.exifinterface.media.b, int, int):void");
    }

    public void flipHorizontally() {
        int i = 1;
        switch (getAttributeInt(TAG_ORIENTATION, 1)) {
            case 1:
                i = 2;
                break;
            case 2:
                break;
            case 3:
                i = 4;
                break;
            case 4:
                i = 3;
                break;
            case 5:
                i = 6;
                break;
            case 6:
                i = 5;
                break;
            case 7:
                i = 8;
                break;
            case 8:
                i = 7;
                break;
            default:
                i = 0;
                break;
        }
        setAttribute(TAG_ORIENTATION, Integer.toString(i));
    }

    public void flipVertically() {
        int i = 1;
        switch (getAttributeInt(TAG_ORIENTATION, 1)) {
            case 1:
                i = 4;
                break;
            case 2:
                i = 3;
                break;
            case 3:
                i = 2;
                break;
            case 4:
                break;
            case 5:
                i = 8;
                break;
            case 6:
                i = 7;
                break;
            case 7:
                i = 6;
                break;
            case 8:
                i = 5;
                break;
            default:
                i = 0;
                break;
        }
        setAttribute(TAG_ORIENTATION, Integer.toString(i));
    }

    /* JADX WARN: Code duplicated, block: B:146:0x01a5  */
    public final int g(BufferedInputStream bufferedInputStream) throws Throwable {
        int i;
        b bVar;
        int i2;
        b bVar2;
        int i3;
        int i4;
        long j;
        bufferedInputStream.mark(5000);
        byte[] bArr = new byte[5000];
        bufferedInputStream.read(bArr);
        bufferedInputStream.reset();
        int i5 = 0;
        while (true) {
            byte[] bArr2 = z;
            if (i5 >= bArr2.length) {
                return 4;
            }
            if (bArr[i5] != bArr2[i5]) {
                byte[] bytes = "FUJIFILMCCD-RAW".getBytes(Charset.defaultCharset());
                for (int i6 = 0; i6 < bytes.length; i6++) {
                    if (bArr[i6] != bytes[i6]) {
                        b bVar3 = null;
                        try {
                            bVar = new b(bArr);
                            try {
                                try {
                                    long j2 = bVar.readInt();
                                    byte[] bArr3 = new byte[4];
                                    bVar.readFully(bArr3);
                                    if (Arrays.equals(bArr3, A)) {
                                        if (j2 == 1) {
                                            j2 = bVar.readLong();
                                            j = 16;
                                            if (j2 < 16) {
                                            }
                                            bVar.close();
                                            i = 0;
                                            i2 = 0;
                                        } else {
                                            j = 8;
                                        }
                                        if (j2 > 5000) {
                                            j2 = 5000;
                                        }
                                        long j3 = j2 - j;
                                        if (j3 < 8) {
                                            bVar.close();
                                            i = 0;
                                            i2 = 0;
                                        } else {
                                            byte[] bArr4 = new byte[4];
                                            long j4 = 0;
                                            boolean z2 = false;
                                            boolean z3 = false;
                                            boolean z4 = false;
                                            while (true) {
                                                if (j4 < j3 / 4) {
                                                    try {
                                                        bVar.readFully(bArr4);
                                                        if (j4 != 1) {
                                                            i = 0;
                                                            try {
                                                                if (Arrays.equals(bArr4, B)) {
                                                                    z2 = true;
                                                                } else if (Arrays.equals(bArr4, C)) {
                                                                    z3 = true;
                                                                } else if (Arrays.equals(bArr4, D) || Arrays.equals(bArr4, E)) {
                                                                    z4 = true;
                                                                }
                                                                if (!z2) {
                                                                    continue;
                                                                } else if (z3) {
                                                                    bVar.close();
                                                                    i2 = 12;
                                                                } else if (z4) {
                                                                    bVar.close();
                                                                    i2 = 15;
                                                                }
                                                            } catch (Exception e) {
                                                                e = e;
                                                                if (w) {
                                                                    Log.d("ExifInterface", "Exception parsing HEIF file type box.", e);
                                                                }
                                                                if (bVar != null) {
                                                                    bVar.close();
                                                                }
                                                                i2 = i;
                                                            }
                                                        }
                                                        j4++;
                                                    } catch (EOFException unused) {
                                                        i = 0;
                                                        bVar.close();
                                                        i2 = i;
                                                    }
                                                } else {
                                                    i = 0;
                                                }
                                                bVar.close();
                                                i2 = i;
                                            }
                                        }
                                    } else {
                                        bVar.close();
                                        i = 0;
                                        i2 = 0;
                                    }
                                } catch (Throwable th) {
                                    th = th;
                                    bVar3 = bVar;
                                    if (bVar3 != null) {
                                        bVar3.close();
                                    }
                                    throw th;
                                }
                            } catch (Exception e2) {
                                e = e2;
                                i = 0;
                            }
                        } catch (Exception e3) {
                            e = e3;
                            i = 0;
                            bVar = null;
                        } catch (Throwable th2) {
                            th = th2;
                            if (bVar3 != null) {
                                bVar3.close();
                            }
                            throw th;
                        }
                        if (i2 != 0) {
                            return i2;
                        }
                        try {
                            bVar2 = new b(bArr);
                            try {
                                ByteOrder byteOrderX = x(bVar2);
                                this.h = byteOrderX;
                                bVar2.a = byteOrderX;
                                short s = bVar2.readShort();
                                i3 = (s == 20306 || s == 21330) ? 1 : i;
                                bVar2.close();
                            } catch (Exception unused2) {
                                if (bVar2 != null) {
                                    bVar2.close();
                                }
                                i3 = i;
                            } catch (Throwable th3) {
                                th = th3;
                                bVar3 = bVar2;
                                if (bVar3 != null) {
                                    bVar3.close();
                                }
                                throw th;
                            }
                        } catch (Exception unused3) {
                            bVar2 = null;
                        } catch (Throwable th4) {
                            th = th4;
                        }
                        if (i3 != 0) {
                            return 7;
                        }
                        try {
                            b bVar4 = new b(bArr);
                            try {
                                ByteOrder byteOrderX2 = x(bVar4);
                                this.h = byteOrderX2;
                                bVar4.a = byteOrderX2;
                                i4 = bVar4.readShort() != 85 ? i : 1;
                                bVar4.close();
                            } catch (Exception unused4) {
                                bVar3 = bVar4;
                                if (bVar3 != null) {
                                    bVar3.close();
                                }
                                i4 = i;
                            } catch (Throwable th5) {
                                th = th5;
                                bVar3 = bVar4;
                                if (bVar3 != null) {
                                    bVar3.close();
                                }
                                throw th;
                            }
                        } catch (Exception unused5) {
                        } catch (Throwable th6) {
                            th = th6;
                        }
                        if (i4 != 0) {
                            return 10;
                        }
                        int i7 = i;
                        while (true) {
                            byte[] bArr5 = H;
                            if (i7 >= bArr5.length) {
                                return 13;
                            }
                            if (bArr[i7] != bArr5[i7]) {
                                int i8 = i;
                                while (true) {
                                    byte[] bArr6 = J;
                                    if (i8 >= bArr6.length) {
                                        int i9 = i;
                                        while (true) {
                                            byte[] bArr7 = K;
                                            if (i9 >= bArr7.length) {
                                                return 14;
                                            }
                                            if (bArr[bArr6.length + i9 + 4] != bArr7[i9]) {
                                                break;
                                            }
                                            i9++;
                                        }
                                    } else {
                                        if (bArr[i8] != bArr6[i8]) {
                                            break;
                                        }
                                        i8++;
                                    }
                                }
                                return i;
                            }
                            i7++;
                        }
                    }
                }
                return 9;
            }
            i5++;
        }
    }

    public double getAltitude(double d) {
        double attributeDouble = getAttributeDouble(TAG_GPS_ALTITUDE, -1.0d);
        int attributeInt = getAttributeInt(TAG_GPS_ALTITUDE_REF, -1);
        if (attributeDouble < 0.0d || attributeInt < 0) {
            return d;
        }
        return attributeDouble * ((double) (attributeInt != 1 ? 1 : -1));
    }

    public String getAttribute(String str) {
        if (str == null) {
            cs.h("tag shouldn't be null");
            return null;
        }
        i70 i70VarD = d(str);
        if (i70VarD != null) {
            if (str.equals(TAG_GPS_TIMESTAMP)) {
                int i = i70VarD.format;
                if (i != 5 && i != 10) {
                    Log.w("ExifInterface", "GPS Timestamp format is not rational. format=" + i70VarD.format);
                    return null;
                }
                k70[] k70VarArr = (k70[]) i70VarD.k(this.h);
                if (k70VarArr == null || k70VarArr.length != 3) {
                    Log.w("ExifInterface", "Invalid GPS Timestamp array. array=" + Arrays.toString(k70VarArr));
                    return null;
                }
                k70 k70Var = k70VarArr[0];
                Integer numValueOf = Integer.valueOf((int) (k70Var.numerator / k70Var.denominator));
                k70 k70Var2 = k70VarArr[1];
                Integer numValueOf2 = Integer.valueOf((int) (k70Var2.numerator / k70Var2.denominator));
                k70 k70Var3 = k70VarArr[2];
                return String.format("%02d:%02d:%02d", numValueOf, numValueOf2, Integer.valueOf((int) (k70Var3.numerator / k70Var3.denominator)));
            }
            boolean zContains = c0.contains(str);
            ByteOrder byteOrder = this.h;
            if (!zContains) {
                return i70VarD.j(byteOrder);
            }
            try {
                return Double.toString(i70VarD.h(byteOrder));
            } catch (NumberFormatException unused) {
            }
        }
        return null;
    }

    public byte[] getAttributeBytes(String str) {
        if (str == null) {
            cs.h("tag shouldn't be null");
            return null;
        }
        i70 i70VarD = d(str);
        if (i70VarD != null) {
            return i70VarD.bytes;
        }
        return null;
    }

    public double getAttributeDouble(String str, double d) {
        if (str == null) {
            cs.h("tag shouldn't be null");
            return 0.0d;
        }
        i70 i70VarD = d(str);
        if (i70VarD != null) {
            try {
                return i70VarD.h(this.h);
            } catch (NumberFormatException unused) {
            }
        }
        return d;
    }

    public int getAttributeInt(String str, int i) {
        if (str == null) {
            cs.h("tag shouldn't be null");
            return 0;
        }
        i70 i70VarD = d(str);
        if (i70VarD != null) {
            try {
                return i70VarD.i(this.h);
            } catch (NumberFormatException unused) {
            }
        }
        return i;
    }

    public long[] getAttributeRange(String str) {
        if (str == null) {
            cs.h("tag shouldn't be null");
            return null;
        }
        if (this.t) {
            my1.k("The underlying file has been modified since being parsed");
            return null;
        }
        i70 i70VarD = d(str);
        if (i70VarD != null) {
            return new long[]{i70VarD.bytesOffset, i70VarD.bytes.length};
        }
        return null;
    }

    public Long getDateTime() {
        return u(getAttribute(TAG_DATETIME), getAttribute(TAG_SUBSEC_TIME), getAttribute(TAG_OFFSET_TIME));
    }

    public Long getDateTimeDigitized() {
        return u(getAttribute(TAG_DATETIME_DIGITIZED), getAttribute(TAG_SUBSEC_TIME_DIGITIZED), getAttribute(TAG_OFFSET_TIME_DIGITIZED));
    }

    public Long getDateTimeOriginal() {
        return u(getAttribute(TAG_DATETIME_ORIGINAL), getAttribute(TAG_SUBSEC_TIME_ORIGINAL), getAttribute(TAG_OFFSET_TIME_ORIGINAL));
    }

    public Long getGpsDateTime() {
        String attribute = getAttribute(TAG_GPS_DATESTAMP);
        String attribute2 = getAttribute(TAG_GPS_TIMESTAMP);
        if (attribute != null && attribute2 != null) {
            Pattern pattern = h0;
            if (pattern.matcher(attribute).matches() || pattern.matcher(attribute2).matches()) {
                String str = attribute + ' ' + attribute2;
                ParsePosition parsePosition = new ParsePosition(0);
                try {
                    Date date = S.parse(str, parsePosition);
                    if (date == null && (date = T.parse(str, parsePosition)) == null) {
                        return null;
                    }
                    return Long.valueOf(date.getTime());
                } catch (IllegalArgumentException unused) {
                }
            }
        }
        return null;
    }

    public double[] getLatLong() {
        String attribute = getAttribute(TAG_GPS_LATITUDE);
        String attribute2 = getAttribute(TAG_GPS_LATITUDE_REF);
        String attribute3 = getAttribute(TAG_GPS_LONGITUDE);
        String attribute4 = getAttribute(TAG_GPS_LONGITUDE_REF);
        if (attribute == null || attribute2 == null || attribute3 == null || attribute4 == null) {
            return null;
        }
        try {
            return new double[]{c(attribute, attribute2), c(attribute3, attribute4)};
        } catch (IllegalArgumentException unused) {
            Log.w("ExifInterface", "Latitude/longitude values are not parsable. ".concat("latValue=" + attribute + ", latRef=" + attribute2 + ", lngValue=" + attribute3 + ", lngRef=" + attribute4));
            return null;
        }
    }

    public int getRotationDegrees() {
        switch (getAttributeInt(TAG_ORIENTATION, 1)) {
            case 3:
            case 4:
                return 180;
            case 5:
            case 8:
                return 270;
            case 6:
            case 7:
                return 90;
            default:
                return 0;
        }
    }

    public byte[] getThumbnail() {
        int i = this.o;
        if (i == 6 || i == 7) {
            return getThumbnailBytes();
        }
        return null;
    }

    public Bitmap getThumbnailBitmap() throws Throwable {
        if (!this.i) {
            return null;
        }
        byte[] thumbnailBytes = this.n;
        if (thumbnailBytes == null) {
            thumbnailBytes = getThumbnailBytes();
            this.n = thumbnailBytes;
        }
        int i = this.o;
        if (i == 6 || i == 7) {
            return BitmapFactory.decodeByteArray(thumbnailBytes, 0, this.m);
        }
        if (i != 1) {
            return null;
        }
        int length = thumbnailBytes.length / 3;
        int[] iArr = new int[length];
        for (int i2 = 0; i2 < length; i2++) {
            byte[] bArr = this.n;
            int i3 = i2 * 3;
            iArr[i2] = (bArr[i3] << 16) + (bArr[i3 + 1] << 8) + bArr[i3 + 2];
        }
        HashMap[] mapArr = this.f;
        i70 i70Var = (i70) mapArr[4].get(TAG_THUMBNAIL_IMAGE_LENGTH);
        i70 i70Var2 = (i70) mapArr[4].get(TAG_THUMBNAIL_IMAGE_WIDTH);
        if (i70Var == null || i70Var2 == null) {
            return null;
        }
        return Bitmap.createBitmap(iArr, i70Var2.i(this.h), i70Var.i(this.h), Bitmap.Config.ARGB_8888);
    }

    /* JADX WARN: Code duplicated, block: B:35:0x0071  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v1, types: [byte[]] */
    /* JADX WARN: Type inference failed for: r1v12 */
    /* JADX WARN: Type inference failed for: r1v13 */
    /* JADX WARN: Type inference failed for: r1v15 */
    /* JADX WARN: Type inference failed for: r1v16 */
    /* JADX WARN: Type inference failed for: r1v17 */
    /* JADX WARN: Type inference failed for: r1v2 */
    /* JADX WARN: Type inference failed for: r1v3 */
    /* JADX WARN: Type inference failed for: r1v4 */
    /* JADX WARN: Type inference failed for: r1v5, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r1v6, types: [android.content.res.AssetManager$AssetInputStream, java.io.Closeable, java.io.InputStream] */
    /* JADX WARN: Type inference failed for: r1v7, types: [java.io.Closeable, java.io.InputStream] */
    /* JADX WARN: Type inference failed for: r1v8 */
    /* JADX WARN: Type inference failed for: r2v0 */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v2, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r2v3 */
    public byte[] getThumbnailBytes() throws Throwable {
        FileDescriptor fileDescriptor;
        ?? fileInputStream;
        ?? r2 = 0;
        r2 = 0;
        if (this.i) {
            ?? fileInputStream2 = this.n;
            try {
                if (fileInputStream2 != 0) {
                    return fileInputStream2;
                }
                try {
                    fileInputStream2 = this.c;
                    if (fileInputStream2 != 0) {
                        try {
                            if (!fileInputStream2.markSupported()) {
                                Log.d("ExifInterface", "Cannot read thumbnail from inputstream without mark/reset support");
                                b43.g(fileInputStream2);
                                return null;
                            }
                            fileInputStream2.reset();
                            fileInputStream = fileInputStream2;
                            fileDescriptor = null;
                            fileInputStream2 = fileInputStream;
                            try {
                                b bVar = new b((InputStream) fileInputStream2);
                                bVar.a(this.l + this.p);
                                byte[] bArr = new byte[this.m];
                                bVar.readFully(bArr);
                                this.n = bArr;
                                b43.g(fileInputStream2);
                                if (fileDescriptor != null) {
                                    b43.f(fileDescriptor);
                                }
                                return bArr;
                            } catch (Exception e) {
                                e = e;
                            }
                        } catch (Exception e2) {
                            e = e2;
                            fileDescriptor = null;
                        } catch (Throwable th) {
                            th = th;
                            fileDescriptor = null;
                        }
                    } else {
                        if (this.a != null) {
                            fileInputStream = new FileInputStream(this.a);
                            fileDescriptor = null;
                            fileInputStream2 = fileInputStream;
                            b bVar2 = new b((InputStream) fileInputStream2);
                            bVar2.a(this.l + this.p);
                            byte[] bArr2 = new byte[this.m];
                            bVar2.readFully(bArr2);
                            this.n = bArr2;
                            b43.g(fileInputStream2);
                            if (fileDescriptor != null) {
                                b43.f(fileDescriptor);
                            }
                            return bArr2;
                        }
                        FileDescriptor fileDescriptorDup = Os.dup(this.b);
                        try {
                            Os.lseek(fileDescriptorDup, 0L, OsConstants.SEEK_SET);
                            fileDescriptor = fileDescriptorDup;
                            fileInputStream2 = new FileInputStream(fileDescriptorDup);
                            b bVar3 = new b((InputStream) fileInputStream2);
                            bVar3.a(this.l + this.p);
                            byte[] bArr3 = new byte[this.m];
                            bVar3.readFully(bArr3);
                            this.n = bArr3;
                            b43.g(fileInputStream2);
                            if (fileDescriptor != null) {
                                b43.f(fileDescriptor);
                            }
                            return bArr3;
                        } catch (Exception e3) {
                            e = e3;
                            fileDescriptor = fileDescriptorDup;
                            fileInputStream2 = 0;
                        } catch (Throwable th2) {
                            th = th2;
                            fileDescriptor = fileDescriptorDup;
                        }
                    }
                } catch (Exception e4) {
                    e = e4;
                    fileInputStream2 = 0;
                    fileDescriptor = null;
                } catch (Throwable th3) {
                    th = th3;
                    fileDescriptor = null;
                }
                Log.d("ExifInterface", "Encountered exception while getting thumbnail", e);
                b43.g(fileInputStream2);
                if (fileDescriptor != null) {
                    b43.f(fileDescriptor);
                }
            } catch (Throwable th4) {
                th = th4;
            }
            r2 = fileInputStream2;
            b43.g(r2);
            if (fileDescriptor != null) {
                b43.f(fileDescriptor);
            }
            throw th;
        }
        return null;
    }

    public long[] getThumbnailRange() {
        if (this.t) {
            my1.k("The underlying file has been modified since being parsed");
            return null;
        }
        if (!this.i || (this.j && !this.k)) {
            return null;
        }
        return new long[]{this.l + this.p, this.m};
    }

    public final void h(l70 l70Var) throws Throwable {
        int i;
        int i2;
        k(l70Var);
        HashMap[] mapArr = this.f;
        i70 i70Var = (i70) mapArr[1].get(TAG_MAKER_NOTE);
        if (i70Var != null) {
            l70 l70Var2 = new l70(i70Var.bytes);
            l70Var2.a = this.h;
            byte[] bArr = F;
            byte[] bArr2 = new byte[bArr.length];
            l70Var2.readFully(bArr2);
            l70Var2.c(0L);
            byte[] bArr3 = G;
            byte[] bArr4 = new byte[bArr3.length];
            l70Var2.readFully(bArr4);
            if (Arrays.equals(bArr2, bArr)) {
                l70Var2.c(8L);
            } else if (Arrays.equals(bArr4, bArr3)) {
                l70Var2.c(12L);
            }
            z(l70Var2, 6);
            i70 i70Var2 = (i70) mapArr[7].get(TAG_ORF_PREVIEW_IMAGE_START);
            i70 i70Var3 = (i70) mapArr[7].get(TAG_ORF_PREVIEW_IMAGE_LENGTH);
            if (i70Var2 != null && i70Var3 != null) {
                mapArr[5].put(TAG_JPEG_INTERCHANGE_FORMAT, i70Var2);
                mapArr[5].put(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH, i70Var3);
            }
            i70 i70Var4 = (i70) mapArr[8].get(TAG_ORF_ASPECT_FRAME);
            if (i70Var4 != null) {
                int[] iArr = (int[]) i70Var4.k(this.h);
                if (iArr == null || iArr.length != 4) {
                    Log.w("ExifInterface", "Invalid aspect frame values. frame=" + Arrays.toString(iArr));
                    return;
                }
                int i3 = iArr[2];
                int i4 = iArr[0];
                if (i3 <= i4 || (i = iArr[3]) <= (i2 = iArr[1])) {
                    return;
                }
                int i5 = (i3 - i4) + 1;
                int i6 = (i - i2) + 1;
                if (i5 < i6) {
                    int i7 = i5 + i6;
                    i6 = i7 - i6;
                    i5 = i7 - i6;
                }
                i70 i70VarF = i70.f(i5, this.h);
                i70 i70VarF2 = i70.f(i6, this.h);
                mapArr[0].put(TAG_IMAGE_WIDTH, i70VarF);
                mapArr[0].put(TAG_IMAGE_LENGTH, i70VarF2);
            }
        }
    }

    public boolean hasAttribute(String str) {
        return d(str) != null;
    }

    public boolean hasThumbnail() {
        return this.i;
    }

    public final void i(b bVar) throws Throwable {
        if (w) {
            Log.d("ExifInterface", "getPngAttributes starting with: " + bVar);
        }
        bVar.a = ByteOrder.BIG_ENDIAN;
        int i = bVar.mPosition;
        bVar.a(H.length);
        boolean z2 = false;
        boolean z3 = false;
        while (true) {
            if (z2 && z3) {
                break;
            }
            try {
                int i2 = bVar.readInt();
                int i3 = bVar.readInt();
                int i4 = bVar.mPosition;
                int i5 = i4 + i2 + 4;
                int i6 = i4 - i;
                if (i6 == 16 && i3 != 1229472850) {
                    throw new IOException("Encountered invalid PNG file--IHDR chunk should appear as the first chunk");
                }
                if (i3 == 1229278788) {
                    break;
                }
                if (i3 == 1700284774 && !z2) {
                    this.p = i6;
                    byte[] bArr = new byte[i2];
                    bVar.readFully(bArr);
                    int i7 = bVar.readInt();
                    CRC32 crc32 = new CRC32();
                    crc32.update(i3 >>> 24);
                    crc32.update(i3 >>> 16);
                    crc32.update(i3 >>> 8);
                    crc32.update(i3);
                    crc32.update(bArr);
                    if (((int) crc32.getValue()) != i7) {
                        throw new IOException("Encountered invalid CRC value for PNG-EXIF chunk.\n recorded CRC value: " + i7 + ", calculated CRC value: " + crc32.getValue());
                    }
                    y(0, bArr);
                    I();
                    F(new b(bArr));
                    z2 = true;
                } else if (i3 == 1767135348 && !z3) {
                    byte[] bArr2 = I;
                    if (i2 >= bArr2.length) {
                        int length = bArr2.length;
                        byte[] bArr3 = new byte[length];
                        bVar.readFully(bArr3);
                        if (Arrays.equals(bArr3, bArr2)) {
                            int i8 = bVar.mPosition - i;
                            int i9 = i2 - length;
                            byte[] bArr4 = new byte[i9];
                            bVar.readFully(bArr4);
                            this.u = new i70(i8, bArr4, 1, i9);
                            z3 = true;
                        }
                    }
                }
                bVar.a(i5 - bVar.mPosition);
            } catch (EOFException e) {
                throw new IOException("Encountered corrupt PNG file.", e);
            }
        }
        this.v = z3;
    }

    public boolean isFlipped() {
        int attributeInt = getAttributeInt(TAG_ORIENTATION, 1);
        return attributeInt == 2 || attributeInt == 7 || attributeInt == 4 || attributeInt == 5;
    }

    public boolean isThumbnailCompressed() {
        if (!this.i) {
            return false;
        }
        int i = this.o;
        return i == 6 || i == 7;
    }

    public final void j(b bVar) throws Throwable {
        boolean z2 = w;
        if (z2) {
            Log.d("ExifInterface", "getRafAttributes starting with: " + bVar);
        }
        bVar.a(84);
        byte[] bArr = new byte[4];
        byte[] bArr2 = new byte[4];
        byte[] bArr3 = new byte[4];
        bVar.readFully(bArr);
        bVar.readFully(bArr2);
        bVar.readFully(bArr3);
        int i = ByteBuffer.wrap(bArr).getInt();
        int i2 = ByteBuffer.wrap(bArr2).getInt();
        int i3 = ByteBuffer.wrap(bArr3).getInt();
        byte[] bArr4 = new byte[i2];
        bVar.a(i - bVar.mPosition);
        bVar.readFully(bArr4);
        f(new b(bArr4), i, 5);
        bVar.a(i3 - bVar.mPosition);
        bVar.a = ByteOrder.BIG_ENDIAN;
        int i4 = bVar.readInt();
        if (z2) {
            Log.d("ExifInterface", "numberOfDirectoryEntry: " + i4);
        }
        for (int i5 = 0; i5 < i4; i5++) {
            int unsignedShort = bVar.readUnsignedShort();
            int unsignedShort2 = bVar.readUnsignedShort();
            if (unsignedShort == X.number) {
                short s = bVar.readShort();
                short s2 = bVar.readShort();
                i70 i70VarF = i70.f(s, this.h);
                i70 i70VarF2 = i70.f(s2, this.h);
                HashMap[] mapArr = this.f;
                mapArr[0].put(TAG_IMAGE_LENGTH, i70VarF);
                mapArr[0].put(TAG_IMAGE_WIDTH, i70VarF2);
                if (z2) {
                    Log.d("ExifInterface", "Updated to length: " + ((int) s) + ", width: " + ((int) s2));
                    return;
                }
                return;
            }
            bVar.a(unsignedShort2);
        }
    }

    public final void k(l70 l70Var) throws Throwable {
        v(l70Var);
        z(l70Var, 0);
        H(l70Var, 0);
        H(l70Var, 5);
        H(l70Var, 4);
        I();
        if (this.d == 8) {
            HashMap[] mapArr = this.f;
            i70 i70Var = (i70) mapArr[1].get(TAG_MAKER_NOTE);
            if (i70Var != null) {
                l70 l70Var2 = new l70(i70Var.bytes);
                l70Var2.a = this.h;
                l70Var2.a(6);
                z(l70Var2, 9);
                i70 i70Var2 = (i70) mapArr[9].get(TAG_COLOR_SPACE);
                if (i70Var2 != null) {
                    mapArr[1].put(TAG_COLOR_SPACE, i70Var2);
                }
            }
        }
    }

    public final void l(l70 l70Var) throws Throwable {
        if (w) {
            Log.d("ExifInterface", "getRw2Attributes starting with: " + l70Var);
        }
        k(l70Var);
        HashMap[] mapArr = this.f;
        i70 i70Var = (i70) mapArr[0].get(TAG_RW2_JPG_FROM_RAW);
        if (i70Var != null) {
            f(new b(i70Var.bytes), (int) i70Var.bytesOffset, 5);
        }
        i70 i70Var2 = (i70) mapArr[0].get(TAG_RW2_ISO);
        i70 i70Var3 = (i70) mapArr[1].get(TAG_PHOTOGRAPHIC_SENSITIVITY);
        if (i70Var2 == null || i70Var3 != null) {
            return;
        }
        mapArr[1].put(TAG_PHOTOGRAPHIC_SENSITIVITY, i70Var2);
    }

    public final boolean m(l70 l70Var) throws IOException {
        byte[] bArr = f0;
        byte[] bArr2 = new byte[bArr.length];
        l70Var.readFully(bArr2);
        if (!Arrays.equals(bArr2, bArr)) {
            Log.w("ExifInterface", "Given data is not EXIF-only.");
            return false;
        }
        byte[] bArrCopyOf = new byte[1024];
        int i = 0;
        while (true) {
            if (i == bArrCopyOf.length) {
                bArrCopyOf = Arrays.copyOf(bArrCopyOf, bArrCopyOf.length * 2);
            }
            int i2 = l70Var.mDataInputStream.read(bArrCopyOf, i, bArrCopyOf.length - i);
            if (i2 == -1) {
                byte[] bArrCopyOf2 = Arrays.copyOf(bArrCopyOf, i);
                this.p = bArr.length;
                y(0, bArrCopyOf2);
                return true;
            }
            i += i2;
            l70Var.mPosition += i2;
        }
    }

    public final void n(b bVar) throws Throwable {
        if (w) {
            Log.d("ExifInterface", "getWebpAttributes starting with: " + bVar);
        }
        bVar.a = ByteOrder.LITTLE_ENDIAN;
        bVar.a(J.length);
        int i = bVar.readInt() + 8;
        byte[] bArr = K;
        bVar.a(bArr.length);
        int length = bArr.length + 8;
        while (true) {
            try {
                byte[] bArr2 = new byte[4];
                bVar.readFully(bArr2);
                int i2 = bVar.readInt();
                int i3 = length + 8;
                if (Arrays.equals(L, bArr2)) {
                    byte[] bArrCopyOfRange = new byte[i2];
                    bVar.readFully(bArrCopyOfRange);
                    byte[] bArr3 = f0;
                    if (b43.y(bArrCopyOfRange, bArr3)) {
                        bArrCopyOfRange = Arrays.copyOfRange(bArrCopyOfRange, bArr3.length, i2);
                    }
                    this.p = i3;
                    y(0, bArrCopyOfRange);
                    F(new b(bArrCopyOfRange));
                    return;
                }
                if (i2 % 2 == 1) {
                    i2++;
                }
                length = i3 + i2;
                if (length == i) {
                    return;
                }
                if (length > i) {
                    throw new IOException("Encountered WebP file with invalid chunk size");
                }
                bVar.a(i2);
            } catch (EOFException e) {
                throw new IOException("Encountered corrupt WebP file.", e);
            }
        }
    }

    public final void p(b bVar, HashMap map) throws Throwable {
        i70 i70Var = (i70) map.get(TAG_JPEG_INTERCHANGE_FORMAT);
        i70 i70Var2 = (i70) map.get(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH);
        if (i70Var == null || i70Var2 == null) {
            return;
        }
        int i = i70Var.i(this.h);
        int i2 = i70Var2.i(this.h);
        if (this.d == 7) {
            i += this.q;
        }
        if (i > 0 && i2 > 0) {
            this.i = true;
            if (this.a == null && this.c == null && this.b == null) {
                byte[] bArr = new byte[i2];
                bVar.a(i);
                bVar.readFully(bArr);
                this.n = bArr;
            }
            this.l = i;
            this.m = i2;
        }
        if (w) {
            Log.d("ExifInterface", "Setting thumbnail attributes with offset: " + i + ", length: " + i2);
        }
    }

    public final void q(String str) throws Throwable {
        if (str == null) {
            cs.h("filename cannot be null");
            return;
        }
        FileInputStream fileInputStream = null;
        this.c = null;
        this.a = str;
        try {
            FileInputStream fileInputStream2 = new FileInputStream(str);
            try {
                if (r(fileInputStream2.getFD())) {
                    this.b = fileInputStream2.getFD();
                } else {
                    this.b = null;
                }
                t(fileInputStream2);
                b43.g(fileInputStream2);
            } catch (Throwable th) {
                th = th;
                fileInputStream = fileInputStream2;
                b43.g(fileInputStream);
                throw th;
            }
        } catch (Throwable th2) {
            th = th2;
        }
    }

    public void resetOrientation() {
        setAttribute(TAG_ORIENTATION, Integer.toString(1));
    }

    public void rotate(int i) {
        if (i % 90 != 0) {
            jj1.h("degree should be a multiple of 90");
            return;
        }
        int attributeInt = getAttributeInt(TAG_ORIENTATION, 1);
        Integer numValueOf = Integer.valueOf(attributeInt);
        List list = x;
        int iIntValue = 0;
        if (list.contains(numValueOf)) {
            int iIndexOf = ((i / 90) + list.indexOf(Integer.valueOf(attributeInt))) % 4;
            iIntValue = ((Integer) list.get(iIndexOf + (iIndexOf < 0 ? 4 : 0))).intValue();
        } else {
            Integer numValueOf2 = Integer.valueOf(attributeInt);
            List list2 = y;
            if (list2.contains(numValueOf2)) {
                int iIndexOf2 = ((i / 90) + list2.indexOf(Integer.valueOf(attributeInt))) % 4;
                iIntValue = ((Integer) list2.get(iIndexOf2 + (iIndexOf2 < 0 ? 4 : 0))).intValue();
            }
        }
        setAttribute(TAG_ORIENTATION, Integer.toString(iIntValue));
    }

    public final boolean s(HashMap map) {
        i70 i70Var = (i70) map.get(TAG_IMAGE_LENGTH);
        i70 i70Var2 = (i70) map.get(TAG_IMAGE_WIDTH);
        if (i70Var == null || i70Var2 == null) {
            return false;
        }
        return i70Var.i(this.h) <= 512 && i70Var2.i(this.h) <= 512;
    }

    /* JADX WARN: Code duplicated, block: B:74:0x00eb A[Catch: all -> 0x00f4, Exception -> 0x00f8, TryCatch #20 {Exception -> 0x00f8, all -> 0x00f4, blocks: (B:72:0x00e7, B:74:0x00eb, B:82:0x010a, B:81:0x00fb), top: B:127:0x00e7 }] */
    /* JADX WARN: Code duplicated, block: B:81:0x00fb A[Catch: all -> 0x00f4, Exception -> 0x00f8, TryCatch #20 {Exception -> 0x00f8, all -> 0x00f4, blocks: (B:72:0x00e7, B:74:0x00eb, B:82:0x010a, B:81:0x00fb), top: B:127:0x00e7 }] */
    /* JADX WARN: Code duplicated, block: B:97:0x0148  */
    public void saveAttributes() throws Throwable {
        FileOutputStream fileOutputStream;
        FileInputStream fileInputStream;
        BufferedOutputStream bufferedOutputStream;
        BufferedInputStream bufferedInputStream;
        FileOutputStream fileOutputStream2;
        FileInputStream fileInputStream2;
        FileOutputStream fileOutputStream3;
        int i = this.d;
        if (i != 4 && i != 13 && i != 14) {
            gi0.l("ExifInterface only supports saving attributes for JPEG, PNG, and WebP formats.");
            return;
        }
        if (this.b == null && this.a == null) {
            gi0.l("ExifInterface does not support saving attributes for the current input.");
            return;
        }
        if (this.i && this.j && !this.k) {
            gi0.l("ExifInterface does not support saving attributes when the image file has non-consecutive thumbnail strips");
            return;
        }
        boolean z2 = true;
        this.t = true;
        this.n = getThumbnail();
        Closeable closeable = null;
        try {
            File fileCreateTempFile = File.createTempFile("temp", "tmp");
            if (this.a != null) {
                fileInputStream = new FileInputStream(this.a);
            } else {
                Os.lseek(this.b, 0L, OsConstants.SEEK_SET);
                fileInputStream = new FileInputStream(this.b);
            }
            try {
                fileOutputStream = new FileOutputStream(fileCreateTempFile);
                try {
                    b43.j(fileInputStream, fileOutputStream);
                    b43.g(fileInputStream);
                    b43.g(fileOutputStream);
                    boolean z3 = false;
                    try {
                        try {
                            try {
                                FileInputStream fileInputStream3 = new FileInputStream(fileCreateTempFile);
                                try {
                                    if (this.a != null) {
                                        fileOutputStream2 = new FileOutputStream(this.a);
                                    } else {
                                        Os.lseek(this.b, 0L, OsConstants.SEEK_SET);
                                        fileOutputStream2 = new FileOutputStream(this.b);
                                    }
                                    try {
                                        bufferedInputStream = new BufferedInputStream(fileInputStream3);
                                        try {
                                            bufferedOutputStream = new BufferedOutputStream(fileOutputStream2);
                                            try {
                                                int i2 = this.d;
                                                if (i2 == 4) {
                                                    C(bufferedInputStream, bufferedOutputStream);
                                                } else if (i2 == 13) {
                                                    D(bufferedInputStream, bufferedOutputStream);
                                                } else if (i2 == 14) {
                                                    E(bufferedInputStream, bufferedOutputStream);
                                                }
                                                b43.g(bufferedInputStream);
                                                b43.g(bufferedOutputStream);
                                                fileCreateTempFile.delete();
                                                this.n = null;
                                            } catch (Exception e) {
                                                e = e;
                                                closeable = fileInputStream3;
                                                try {
                                                    fileInputStream2 = new FileInputStream(fileCreateTempFile);
                                                    try {
                                                        if (this.a != null) {
                                                            fileOutputStream3 = new FileOutputStream(this.a);
                                                        } else {
                                                            Os.lseek(this.b, 0L, OsConstants.SEEK_SET);
                                                            fileOutputStream3 = new FileOutputStream(this.b);
                                                        }
                                                        fileOutputStream2 = fileOutputStream3;
                                                        b43.j(fileInputStream2, fileOutputStream2);
                                                        b43.g(fileInputStream2);
                                                        b43.g(fileOutputStream2);
                                                        throw new IOException("Failed to save new file", e);
                                                    } catch (Exception e2) {
                                                        e = e2;
                                                        closeable = fileInputStream2;
                                                        try {
                                                            throw new IOException("Failed to save new file. Original file is stored in " + fileCreateTempFile.getAbsolutePath(), e);
                                                        } catch (Throwable th) {
                                                            th = th;
                                                            try {
                                                                b43.g(closeable);
                                                                b43.g(fileOutputStream2);
                                                                throw th;
                                                            } catch (Throwable th2) {
                                                                th = th2;
                                                                z3 = z2;
                                                                closeable = bufferedInputStream;
                                                                b43.g(closeable);
                                                                b43.g(bufferedOutputStream);
                                                                if (!z3) {
                                                                    fileCreateTempFile.delete();
                                                                }
                                                                throw th;
                                                            }
                                                        }
                                                    } catch (Throwable th3) {
                                                        th = th3;
                                                        closeable = fileInputStream2;
                                                        z2 = false;
                                                        b43.g(closeable);
                                                        b43.g(fileOutputStream2);
                                                        throw th;
                                                    }
                                                } catch (Exception e3) {
                                                    e = e3;
                                                } catch (Throwable th4) {
                                                    th = th4;
                                                }
                                            }
                                        } catch (Exception e4) {
                                            e = e4;
                                            bufferedOutputStream = null;
                                        } catch (Throwable th5) {
                                            th = th5;
                                            bufferedOutputStream = null;
                                            closeable = bufferedInputStream;
                                            b43.g(closeable);
                                            b43.g(bufferedOutputStream);
                                            if (!z3) {
                                                fileCreateTempFile.delete();
                                            }
                                            throw th;
                                        }
                                    } catch (Exception e5) {
                                        e = e5;
                                        bufferedInputStream = null;
                                        bufferedOutputStream = bufferedInputStream;
                                        closeable = fileInputStream3;
                                        fileInputStream2 = new FileInputStream(fileCreateTempFile);
                                        if (this.a != null) {
                                            fileOutputStream3 = new FileOutputStream(this.a);
                                        } else {
                                            Os.lseek(this.b, 0L, OsConstants.SEEK_SET);
                                            fileOutputStream3 = new FileOutputStream(this.b);
                                        }
                                        fileOutputStream2 = fileOutputStream3;
                                        b43.j(fileInputStream2, fileOutputStream2);
                                        b43.g(fileInputStream2);
                                        b43.g(fileOutputStream2);
                                        throw new IOException("Failed to save new file", e);
                                    }
                                } catch (Exception e6) {
                                    e = e6;
                                    fileOutputStream2 = null;
                                    bufferedInputStream = null;
                                }
                            } catch (Exception e7) {
                                e = e7;
                                fileOutputStream2 = null;
                                bufferedInputStream = null;
                                bufferedOutputStream = null;
                            }
                        } catch (Throwable th6) {
                            th = th6;
                            bufferedOutputStream = null;
                            b43.g(closeable);
                            b43.g(bufferedOutputStream);
                            if (!z3) {
                                fileCreateTempFile.delete();
                            }
                            throw th;
                        }
                    } catch (Throwable th7) {
                        th = th7;
                    }
                } catch (Exception e8) {
                    e = e8;
                    closeable = fileInputStream;
                    try {
                        throw new IOException("Failed to copy original file to temp file", e);
                    } catch (Throwable th8) {
                        th = th8;
                        b43.g(closeable);
                        b43.g(fileOutputStream);
                        throw th;
                    }
                } catch (Throwable th9) {
                    th = th9;
                    closeable = fileInputStream;
                    b43.g(closeable);
                    b43.g(fileOutputStream);
                    throw th;
                }
            } catch (Exception e9) {
                e = e9;
                fileOutputStream = null;
            } catch (Throwable th10) {
                th = th10;
                fileOutputStream = null;
            }
        } catch (Exception e10) {
            e = e10;
            fileOutputStream = null;
        } catch (Throwable th11) {
            th = th11;
            fileOutputStream = null;
        }
    }

    public void setAltitude(double d) {
        String str = d >= 0.0d ? "0" : "1";
        setAttribute(TAG_GPS_ALTITUDE, k70.a(Math.abs(d)).toString());
        setAttribute(TAG_GPS_ALTITUDE_REF, str);
    }

    public void setAttribute(String str, String str2) {
        int i;
        j70 j70Var;
        int i2;
        int i3;
        boolean z2;
        int i4;
        char c;
        String str3 = str;
        String strReplaceAll = str2;
        if (str3 == null) {
            cs.h("tag shouldn't be null");
            return;
        }
        boolean zEquals = TAG_ISO_SPEED_RATINGS.equals(str3);
        boolean z3 = w;
        if (zEquals) {
            if (z3) {
                Log.d("ExifInterface", "setAttribute: Replacing TAG_ISO_SPEED_RATINGS with TAG_PHOTOGRAPHIC_SENSITIVITY.");
            }
            str3 = TAG_PHOTOGRAPHIC_SENSITIVITY;
        }
        int i5 = 2;
        int i6 = 1;
        if (strReplaceAll != null) {
            if (c0.contains(str3) && !strReplaceAll.contains("/")) {
                try {
                    strReplaceAll = k70.a(Double.parseDouble(strReplaceAll)).toString();
                } catch (NumberFormatException unused) {
                    Log.w("ExifInterface", "Invalid value for " + str3 + " : " + strReplaceAll);
                    return;
                }
            } else if (str3.equals(TAG_GPS_TIMESTAMP)) {
                Matcher matcher = i0.matcher(strReplaceAll);
                if (!matcher.find()) {
                    Log.w("ExifInterface", "Invalid value for " + str3 + " : " + strReplaceAll);
                    return;
                }
                strReplaceAll = Integer.parseInt(matcher.group(1)) + "/1," + Integer.parseInt(matcher.group(2)) + "/1," + Integer.parseInt(matcher.group(3)) + "/1";
            } else if (TAG_DATETIME.equals(str3) || TAG_DATETIME_ORIGINAL.equals(str3) || TAG_DATETIME_DIGITIZED.equals(str3)) {
                boolean zFind = j0.matcher(strReplaceAll).find();
                boolean zFind2 = k0.matcher(strReplaceAll).find();
                if (strReplaceAll.length() != 19 || (!zFind && !zFind2)) {
                    Log.w("ExifInterface", "Invalid value for " + str3 + " : " + strReplaceAll);
                    return;
                }
                if (zFind2) {
                    strReplaceAll = strReplaceAll.replaceAll("-", ":");
                }
            }
        }
        boolean zEquals2 = TAG_XMP.equals(str3);
        int i7 = 12;
        int i8 = 9;
        int i9 = 4;
        HashMap[] mapArr = this.f;
        if (zEquals2) {
            boolean z4 = mapArr[0].containsKey(TAG_XMP) || mapArr[5].containsKey(TAG_XMP);
            int i10 = this.d;
            if (i10 != 4) {
                i = 0;
                c = (i10 == 9 || i10 == 15 || i10 == 12 || i10 == 13) ? (char) 2 : (char) 1;
            } else {
                i = 0;
                c = 3;
            }
            if ((c == 2 && (this.u != null || !z4)) || (c == 3 && !z4)) {
                this.u = strReplaceAll != null ? i70.a(strReplaceAll) : null;
                return;
            }
        } else {
            i = 0;
        }
        int i11 = i;
        while (i11 < Y.length) {
            if ((i11 != i9 || this.i) && (j70Var = (j70) b0[i11].get(str3)) != null) {
                if (strReplaceAll != null) {
                    Pair pairO = o(strReplaceAll);
                    int i12 = i8;
                    int i13 = -1;
                    if (j70Var.primaryFormat == ((Integer) pairO.first).intValue() || j70Var.primaryFormat == ((Integer) pairO.second).intValue()) {
                        i2 = j70Var.primaryFormat;
                    } else {
                        int i14 = j70Var.secondaryFormat;
                        if (i14 == -1 || !(i14 == ((Integer) pairO.first).intValue() || j70Var.secondaryFormat == ((Integer) pairO.second).intValue())) {
                            int i15 = j70Var.primaryFormat;
                            if (i15 == i6 || i15 == 7 || i15 == i5) {
                                i2 = i15;
                            } else if (z3) {
                                StringBuilder sbV = b2.v("Given tag (", str3, ") value didn't match with one of expected formats: ");
                                int i16 = j70Var.primaryFormat;
                                String[] strArr = U;
                                sbV.append(strArr[i16]);
                                sbV.append(j70Var.secondaryFormat == -1 ? "" : ", " + strArr[j70Var.secondaryFormat]);
                                sbV.append(" (guess: ");
                                sbV.append(strArr[((Integer) pairO.first).intValue()]);
                                sbV.append(((Integer) pairO.second).intValue() != -1 ? ", " + strArr[((Integer) pairO.second).intValue()] : "");
                                sbV.append(")");
                                Log.d("ExifInterface", sbV.toString());
                            }
                        } else {
                            i2 = j70Var.secondaryFormat;
                        }
                    }
                    int[] iArr = V;
                    switch (i2) {
                        case 1:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            mapArr[i3].put(str3, i70.a(strReplaceAll));
                            continue;
                        case 2:
                        case 7:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            mapArr[i3].put(str3, i70.b(strReplaceAll));
                            continue;
                        case 3:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            String[] strArrSplit = strReplaceAll.split(",", -1);
                            int[] iArr2 = new int[strArrSplit.length];
                            for (int i17 = i; i17 < strArrSplit.length; i17++) {
                                iArr2[i17] = Integer.parseInt(strArrSplit[i17]);
                            }
                            mapArr[i3].put(str3, i70.g(iArr2, this.h));
                            continue;
                        case 4:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            String[] strArrSplit2 = strReplaceAll.split(",", -1);
                            long[] jArr = new long[strArrSplit2.length];
                            for (int i18 = i; i18 < strArrSplit2.length; i18++) {
                                jArr[i18] = Long.parseLong(strArrSplit2[i18]);
                            }
                            mapArr[i3].put(str3, i70.d(jArr, this.h));
                            continue;
                        case 5:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            int i19 = -1;
                            String[] strArrSplit3 = strReplaceAll.split(",", -1);
                            k70[] k70VarArr = new k70[strArrSplit3.length];
                            int i20 = i;
                            while (i20 < strArrSplit3.length) {
                                String[] strArrSplit4 = strArrSplit3[i20].split("/", i19);
                                k70VarArr[i20] = new k70((long) Double.parseDouble(strArrSplit4[i]), (long) Double.parseDouble(strArrSplit4[i4]));
                                i20++;
                                i19 = -1;
                            }
                            mapArr[i3].put(str3, i70.e(k70VarArr, this.h));
                            continue;
                        case 6:
                        case 8:
                        case 11:
                        default:
                            if (z3) {
                                Log.d("ExifInterface", "Data format isn't one of expected formats: " + i2);
                            }
                            break;
                        case 9:
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            String[] strArrSplit5 = strReplaceAll.split(",", -1);
                            int length = strArrSplit5.length;
                            int[] iArr3 = new int[length];
                            for (int i21 = i; i21 < strArrSplit5.length; i21++) {
                                iArr3[i21] = Integer.parseInt(strArrSplit5[i21]);
                            }
                            HashMap map = mapArr[i3];
                            ByteOrder byteOrder = this.h;
                            ByteBuffer byteBufferWrap = ByteBuffer.wrap(new byte[iArr[i12] * length]);
                            byteBufferWrap.order(byteOrder);
                            for (int i22 = i; i22 < length; i22++) {
                                byteBufferWrap.putInt(iArr3[i22]);
                            }
                            map.put(str3, new i70(i12, length, byteBufferWrap.array()));
                            continue;
                        case 10:
                            int i23 = i6;
                            String[] strArrSplit6 = strReplaceAll.split(",", -1);
                            int length2 = strArrSplit6.length;
                            k70[] k70VarArr2 = new k70[length2];
                            int i24 = i;
                            while (i24 < strArrSplit6.length) {
                                String[] strArrSplit7 = strArrSplit6[i24].split("/", i13);
                                int i25 = i23;
                                int i26 = i24;
                                k70VarArr2[i26] = new k70((long) Double.parseDouble(strArrSplit7[i]), (long) Double.parseDouble(strArrSplit7[i25]));
                                i24 = i26 + 1;
                                i23 = i25;
                                z3 = z3;
                                i11 = i11;
                                i13 = -1;
                            }
                            i3 = i11;
                            z2 = z3;
                            i4 = i23;
                            HashMap map2 = mapArr[i3];
                            ByteOrder byteOrder2 = this.h;
                            ByteBuffer byteBufferWrap2 = ByteBuffer.wrap(new byte[iArr[10] * length2]);
                            byteBufferWrap2.order(byteOrder2);
                            for (int i27 = i; i27 < length2; i27++) {
                                k70 k70Var = k70VarArr2[i27];
                                byteBufferWrap2.putInt((int) k70Var.numerator);
                                byteBufferWrap2.putInt((int) k70Var.denominator);
                            }
                            map2.put(str3, new i70(10, length2, byteBufferWrap2.array()));
                            continue;
                        case 12:
                            String[] strArrSplit8 = strReplaceAll.split(",", -1);
                            int length3 = strArrSplit8.length;
                            double[] dArr = new double[length3];
                            for (int i28 = i; i28 < strArrSplit8.length; i28++) {
                                dArr[i28] = Double.parseDouble(strArrSplit8[i28]);
                            }
                            HashMap map3 = mapArr[i11];
                            ByteOrder byteOrder3 = this.h;
                            ByteBuffer byteBufferWrap3 = ByteBuffer.wrap(new byte[iArr[i7] * length3]);
                            byteBufferWrap3.order(byteOrder3);
                            int i29 = i;
                            while (i29 < length3) {
                                byteBufferWrap3.putDouble(dArr[i29]);
                                i29++;
                                i6 = i6;
                                map3 = map3;
                            }
                            map3.put(str3, new i70(i7, length3, byteBufferWrap3.array()));
                            i3 = i11;
                            z2 = z3;
                            i4 = i6;
                            continue;
                    }
                } else {
                    mapArr[i11].remove(str3);
                }
                i3 = i11;
                z2 = z3;
                i4 = i6;
            } else {
                i3 = i11;
                z2 = z3;
                i4 = i6;
            }
            i11 = i3 + 1;
            i6 = i4;
            z3 = z2;
            i5 = 2;
            i7 = 12;
            i8 = 9;
            i9 = 4;
        }
    }

    public void setDateTime(Long l) {
        if (l == null) {
            cs.h("Timestamp should not be null.");
            return;
        }
        if (l.longValue() < 0) {
            jj1.h("Timestamp should a positive value.");
            return;
        }
        String string = Long.toString(l.longValue() % 1000);
        for (int length = string.length(); length < 3; length++) {
            string = "0".concat(string);
        }
        setAttribute(TAG_DATETIME, S.format(new Date(l.longValue())));
        setAttribute(TAG_SUBSEC_TIME, string);
    }

    public void setGpsInfo(Location location) {
        if (location == null) {
            return;
        }
        setAttribute(TAG_GPS_PROCESSING_METHOD, location.getProvider());
        setLatLong(location.getLatitude(), location.getLongitude());
        setAltitude(location.getAltitude());
        setAttribute(TAG_GPS_SPEED_REF, "K");
        setAttribute(TAG_GPS_SPEED, k70.a((location.getSpeed() * 3600.0f) / 1000.0f).toString());
        String[] strArrSplit = S.format(new Date(location.getTime())).split("\\s+", -1);
        setAttribute(TAG_GPS_DATESTAMP, strArrSplit[0]);
        setAttribute(TAG_GPS_TIMESTAMP, strArrSplit[1]);
    }

    public void setLatLong(double d, double d2) {
        if (d < -90.0d || d > 90.0d || Double.isNaN(d)) {
            throw new IllegalArgumentException("Latitude value " + d + " is not valid.");
        }
        if (d2 < -180.0d || d2 > 180.0d || Double.isNaN(d2)) {
            throw new IllegalArgumentException("Longitude value " + d2 + " is not valid.");
        }
        setAttribute(TAG_GPS_LATITUDE_REF, d >= 0.0d ? "N" : LATITUDE_SOUTH);
        setAttribute(TAG_GPS_LATITUDE, b(Math.abs(d)));
        setAttribute(TAG_GPS_LONGITUDE_REF, d2 >= 0.0d ? LONGITUDE_EAST : LONGITUDE_WEST);
        setAttribute(TAG_GPS_LONGITUDE, b(Math.abs(d2)));
    }

    public final void t(InputStream inputStream) {
        boolean z2 = w;
        for (int i = 0; i < Y.length; i++) {
            try {
                try {
                    this.f[i] = new HashMap();
                } catch (IOException | UnsupportedOperationException e) {
                    if (z2) {
                        Log.w("ExifInterface", "Invalid image: ExifInterface got an unsupported image format file (ExifInterface supports JPEG and some RAW image formats only) or a corrupted JPEG file to ExifInterface.", e);
                    }
                    a();
                    if (z2) {
                        w();
                        return;
                    }
                    return;
                }
            } catch (Throwable th) {
                a();
                if (z2) {
                    w();
                }
                throw th;
            }
        }
        boolean z3 = this.e;
        if (!z3) {
            BufferedInputStream bufferedInputStream = new BufferedInputStream(inputStream, 5000);
            this.d = g(bufferedInputStream);
            inputStream = bufferedInputStream;
        }
        int i2 = this.d;
        if (i2 == 4 || i2 == 9 || i2 == 13 || i2 == 14) {
            b bVar = new b(inputStream);
            int i3 = this.d;
            if (i3 == 4) {
                f(bVar, 0, 0);
            } else if (i3 == 13) {
                i(bVar);
            } else if (i3 == 9) {
                j(bVar);
            } else if (i3 == 14) {
                n(bVar);
            }
        } else {
            l70 l70Var = new l70(inputStream);
            if (!z3) {
                int i4 = this.d;
                if (i4 == 12 || i4 == 15) {
                    e(l70Var, i4);
                } else if (i4 == 7) {
                    h(l70Var);
                } else if (i4 == 10) {
                    l(l70Var);
                } else {
                    k(l70Var);
                }
            } else if (!m(l70Var)) {
                a();
                if (z2) {
                    w();
                    return;
                }
                return;
            }
            l70Var.c(this.p);
            F(l70Var);
        }
        a();
        if (z2) {
            w();
        }
    }

    public final void v(l70 l70Var) throws IOException {
        ByteOrder byteOrderX = x(l70Var);
        this.h = byteOrderX;
        l70Var.a = byteOrderX;
        int unsignedShort = l70Var.readUnsignedShort();
        int i = this.d;
        if (i != 7 && i != 10 && unsignedShort != 42) {
            v20.g(Integer.toHexString(unsignedShort), "Invalid start code: ");
            return;
        }
        int i2 = l70Var.readInt();
        if (i2 < 8) {
            gi0.l(b2.j(i2, "Invalid first Ifd offset: "));
            return;
        }
        int i3 = i2 - 8;
        if (i3 > 0) {
            l70Var.a(i3);
        }
    }

    public final void w() {
        int i = 0;
        while (true) {
            HashMap[] mapArr = this.f;
            if (i >= mapArr.length) {
                return;
            }
            StringBuilder sbT = b2.t(i, "The size of tag group[", "]: ");
            sbT.append(mapArr[i].size());
            Log.d("ExifInterface", sbT.toString());
            for (Map.Entry entry : mapArr[i].entrySet()) {
                i70 i70Var = (i70) entry.getValue();
                Log.d("ExifInterface", "tagName: " + ((String) entry.getKey()) + ", tagType: " + i70Var.toString() + ", tagValue: '" + i70Var.j(this.h) + "'");
            }
            i++;
        }
    }

    public final void y(int i, byte[] bArr) throws IOException {
        l70 l70Var = new l70(bArr);
        v(l70Var);
        z(l70Var, i);
    }

    /* JADX WARN: Code duplicated, block: B:100:0x022b  */
    /* JADX WARN: Code duplicated, block: B:107:0x023c  */
    /* JADX WARN: Code duplicated, block: B:108:0x0241  */
    /* JADX WARN: Code duplicated, block: B:109:0x024d  */
    /* JADX WARN: Code duplicated, block: B:111:0x0254  */
    /* JADX WARN: Code duplicated, block: B:114:0x0272 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:123:0x02b0 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:124:0x02b2  */
    /* JADX WARN: Code duplicated, block: B:126:0x02c2  */
    /* JADX WARN: Code duplicated, block: B:129:0x02df  */
    /* JADX WARN: Code duplicated, block: B:131:0x030d  */
    /* JADX WARN: Code duplicated, block: B:145:0x0350  */
    /* JADX WARN: Code duplicated, block: B:172:0x0353 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:25:0x00bb  */
    /* JADX WARN: Code duplicated, block: B:67:0x0153  */
    /* JADX WARN: Code duplicated, block: B:70:0x016a  */
    /* JADX WARN: Code duplicated, block: B:71:0x0171  */
    /* JADX WARN: Code duplicated, block: B:73:0x0179  */
    /* JADX WARN: Code duplicated, block: B:75:0x017f  */
    /* JADX WARN: Code duplicated, block: B:76:0x0195  */
    /* JADX WARN: Code duplicated, block: B:79:0x019e  */
    /* JADX WARN: Code duplicated, block: B:81:0x01a8  */
    /* JADX WARN: Code duplicated, block: B:82:0x01aa  */
    /* JADX WARN: Code duplicated, block: B:83:0x01ad  */
    /* JADX WARN: Code duplicated, block: B:89:0x01f2  */
    /* JADX WARN: Code duplicated, block: B:92:0x0206  */
    /* JADX WARN: Code duplicated, block: B:94:0x0221  */
    /* JADX WARN: Code duplicated, block: B:96:0x0224  */
    /* JADX WARN: Code duplicated, block: B:98:0x0227  */
    /* JADX WARN: Instruction removed from duplicated block: B:124:0x02b2, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:126:0x02c2, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:67:0x0153, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:75:0x017f, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:92:0x0206, please report this as an issue */
    public final void z(l70 l70Var, int i) throws IOException {
        HashMap[] mapArr;
        int i2;
        int i3;
        long j;
        boolean z2;
        int i4;
        short s;
        Integer num;
        long j2;
        int unsignedShort;
        long j3;
        String str;
        int i5;
        int i6 = l70Var.mPosition;
        int i7 = l70Var.c;
        Integer numValueOf = Integer.valueOf(i6);
        HashSet hashSet = this.g;
        hashSet.add(numValueOf);
        short s2 = l70Var.readShort();
        boolean z3 = w;
        if (z3) {
            Log.d("ExifInterface", "numberOfDirectoryEntry: " + ((int) s2));
        }
        if (s2 <= 0) {
            return;
        }
        short s3 = 0;
        while (true) {
            mapArr = this.f;
            if (s3 >= s2) {
                break;
            }
            int unsignedShort2 = l70Var.readUnsignedShort();
            int unsignedShort3 = l70Var.readUnsignedShort();
            int i8 = l70Var.readInt();
            long j4 = ((long) l70Var.mPosition) + 4;
            short s4 = s2;
            j70 j70Var = (j70) a0[i].get(Integer.valueOf(unsignedShort2));
            if (z3) {
                i2 = 3;
                Log.d("ExifInterface", String.format("ifdType: %d, tagNumber: %d, tagName: %s, dataFormat: %d, numberOfComponents: %d", Integer.valueOf(i), Integer.valueOf(unsignedShort2), j70Var != null ? j70Var.name : null, Integer.valueOf(unsignedShort3), Integer.valueOf(i8)));
            } else {
                i2 = 3;
            }
            if (j70Var == null) {
                if (z3) {
                    Log.d("ExifInterface", "Skip the tag entry since tag number is not defined: " + unsignedShort2);
                }
                i3 = unsignedShort2;
            } else {
                if (unsignedShort3 > 0) {
                    int[] iArr = V;
                    if (unsignedShort3 >= iArr.length) {
                        i3 = unsignedShort2;
                        if (z3 != 0) {
                            Log.d("ExifInterface", "Skip the tag entry since data format is invalid: " + unsignedShort3);
                        }
                    } else {
                        int i9 = j70Var.primaryFormat;
                        if (i9 == 7 || unsignedShort3 == 7 || i9 == unsignedShort3 || (i4 = j70Var.secondaryFormat) == unsignedShort3) {
                            i3 = unsignedShort2;
                        } else {
                            i3 = unsignedShort2;
                            if (((i9 != 4 && i4 != 4) || unsignedShort3 != i2) && (((i9 != 9 && i4 != 9) || unsignedShort3 != 8) && ((i9 != 12 && i4 != 12) || unsignedShort3 != 11))) {
                                if (z3 != 0) {
                                    Log.d("ExifInterface", "Skip the tag entry since data format (" + U[unsignedShort3] + ") is unexpected for tag: " + j70Var.name);
                                }
                            }
                        }
                        if (unsignedShort3 == 7) {
                            unsignedShort3 = i9;
                        }
                        j = ((long) iArr[unsignedShort3]) * ((long) i8);
                        if (j < 0 || j > hv1.NodeLinkMask) {
                            if (z3 != 0) {
                                Log.d("ExifInterface", "Skip the tag entry since the number of components is invalid: " + i8);
                            }
                            z2 = false;
                            j = j;
                        } else {
                            z2 = true;
                        }
                    }
                } else {
                    i3 = unsignedShort2;
                    if (z3 != 0) {
                        Log.d("ExifInterface", "Skip the tag entry since data format is invalid: " + unsignedShort3);
                    }
                }
                if (z2) {
                    s = s3;
                    if (j > 4) {
                        i5 = l70Var.readInt();
                        if (z3 != 0) {
                            Log.d("ExifInterface", "seek to data offset: " + i5);
                        }
                        if (this.d != 7) {
                            if (TAG_MAKER_NOTE.equals(j70Var.name)) {
                                this.q = i5;
                            } else if (i != 6 && TAG_ORF_THUMBNAIL_IMAGE.equals(j70Var.name)) {
                                this.r = i5;
                                this.s = i8;
                                i70 i70VarF = i70.f(6, this.h);
                                i70 i70VarC = i70.c(this.r, this.h);
                                i70 i70VarC2 = i70.c(this.s, this.h);
                                mapArr[4].put(TAG_COMPRESSION, i70VarF);
                                mapArr[4].put(TAG_JPEG_INTERCHANGE_FORMAT, i70VarC);
                                mapArr[4].put(TAG_JPEG_INTERCHANGE_FORMAT_LENGTH, i70VarC2);
                            }
                        }
                        l70Var.c(i5);
                    } else {
                        j4 = j4;
                        i8 = i8;
                        mapArr = mapArr;
                    }
                    num = (Integer) d0.get(Integer.valueOf(i3));
                    if (z3 != 0) {
                        Log.d("ExifInterface", "nextIfdType: " + num + " byteCount: " + j);
                    }
                    if (num != null) {
                        if (unsignedShort3 != 3) {
                            if (unsignedShort3 != 4) {
                                j3 = ((long) l70Var.readInt()) & 4294967295L;
                            } else if (unsignedShort3 == 8) {
                                unsignedShort = l70Var.readShort();
                            } else if (unsignedShort3 != 9 || unsignedShort3 == 13) {
                                unsignedShort = l70Var.readInt();
                            } else {
                                j3 = -1;
                            }
                            if (z3 != 0) {
                                Log.d("ExifInterface", String.format("Offset: %d, tagName: %s", Long.valueOf(j3), j70Var.name));
                            }
                            if (j3 > 0 || (i7 != -1 && j3 >= i7)) {
                                if (z3 != 0) {
                                    str = "Skip jump into the IFD since its offset is invalid: " + j3;
                                    if (i7 != -1) {
                                        str = str + " (total length: " + i7 + ")";
                                    }
                                    Log.d("ExifInterface", str);
                                }
                            } else if (!hashSet.contains(Integer.valueOf((int) j3))) {
                                l70Var.c(j3);
                                z(l70Var, num.intValue());
                            } else if (z3 != 0) {
                                Log.d("ExifInterface", "Skip jump into the IFD since it has already been read: IfdType " + num + " (at " + j3 + ")");
                            }
                            l70Var.c(j4);
                        } else {
                            unsignedShort = l70Var.readUnsignedShort();
                        }
                        j3 = unsignedShort;
                        if (z3 != 0) {
                            Log.d("ExifInterface", String.format("Offset: %d, tagName: %s", Long.valueOf(j3), j70Var.name));
                        }
                        if (j3 > 0) {
                            if (z3 != 0) {
                                str = "Skip jump into the IFD since its offset is invalid: " + j3;
                                if (i7 != -1) {
                                    str = str + " (total length: " + i7 + ")";
                                }
                                Log.d("ExifInterface", str);
                            }
                        } else if (z3 != 0) {
                            str = "Skip jump into the IFD since its offset is invalid: " + j3;
                            if (i7 != -1) {
                                str = str + " (total length: " + i7 + ")";
                            }
                            Log.d("ExifInterface", str);
                        }
                        l70Var.c(j4);
                    } else {
                        j2 = j4;
                        int i10 = l70Var.mPosition + this.p;
                        byte[] bArr = new byte[(int) j];
                        l70Var.readFully(bArr);
                        i70 i70Var = new i70(i10, bArr, unsignedShort3, i8);
                        mapArr[i].put(j70Var.name, i70Var);
                        if (TAG_DNG_VERSION.equals(j70Var.name)) {
                            this.d = 3;
                        }
                        if (((!TAG_MAKE.equals(j70Var.name) || TAG_MODEL.equals(j70Var.name)) && i70Var.j(this.h).contains("PENTAX")) || (TAG_COMPRESSION.equals(j70Var.name) && i70Var.i(this.h) == 65535)) {
                            this.d = 8;
                        }
                        if (l70Var.mPosition != j2) {
                            l70Var.c(j2);
                        }
                    }
                } else {
                    l70Var.c(j4);
                    s = s3;
                }
                s3 = (short) (s + 1);
                s2 = s4;
                z3 = z3;
            }
            z2 = false;
            j = 0;
            if (z2) {
                l70Var.c(j4);
                s = s3;
            } else {
                s = s3;
                if (j > 4) {
                    i5 = l70Var.readInt();
                    if (z3 != 0) {
                        Log.d("ExifInterface", "seek to data offset: " + i5);
                    }
                    if (this.d != 7) {
                        if (TAG_MAKER_NOTE.equals(j70Var.name)) {
                            this.q = i5;
                        } else if (i != 6) {
                        }
                    }
                    l70Var.c(i5);
                } else {
                    j4 = j4;
                    i8 = i8;
                    mapArr = mapArr;
                }
                num = (Integer) d0.get(Integer.valueOf(i3));
                if (z3 != 0) {
                    Log.d("ExifInterface", "nextIfdType: " + num + " byteCount: " + j);
                }
                if (num != null) {
                    if (unsignedShort3 != 3) {
                        if (unsignedShort3 != 4) {
                            j3 = ((long) l70Var.readInt()) & 4294967295L;
                        } else if (unsignedShort3 == 8) {
                            if (unsignedShort3 != 9) {
                            }
                            unsignedShort = l70Var.readInt();
                        } else {
                            unsignedShort = l70Var.readShort();
                        }
                        if (z3 != 0) {
                            Log.d("ExifInterface", String.format("Offset: %d, tagName: %s", Long.valueOf(j3), j70Var.name));
                        }
                        if (j3 > 0) {
                            if (z3 != 0) {
                                str = "Skip jump into the IFD since its offset is invalid: " + j3;
                                if (i7 != -1) {
                                    str = str + " (total length: " + i7 + ")";
                                }
                                Log.d("ExifInterface", str);
                            }
                        } else if (z3 != 0) {
                            str = "Skip jump into the IFD since its offset is invalid: " + j3;
                            if (i7 != -1) {
                                str = str + " (total length: " + i7 + ")";
                            }
                            Log.d("ExifInterface", str);
                        }
                        l70Var.c(j4);
                    } else {
                        unsignedShort = l70Var.readUnsignedShort();
                    }
                    j3 = unsignedShort;
                    if (z3 != 0) {
                        Log.d("ExifInterface", String.format("Offset: %d, tagName: %s", Long.valueOf(j3), j70Var.name));
                    }
                    if (j3 > 0) {
                        if (z3 != 0) {
                            str = "Skip jump into the IFD since its offset is invalid: " + j3;
                            if (i7 != -1) {
                                str = str + " (total length: " + i7 + ")";
                            }
                            Log.d("ExifInterface", str);
                        }
                    } else if (z3 != 0) {
                        str = "Skip jump into the IFD since its offset is invalid: " + j3;
                        if (i7 != -1) {
                            str = str + " (total length: " + i7 + ")";
                        }
                        Log.d("ExifInterface", str);
                    }
                    l70Var.c(j4);
                } else {
                    j2 = j4;
                    int i11 = l70Var.mPosition + this.p;
                    byte[] bArr2 = new byte[(int) j];
                    l70Var.readFully(bArr2);
                    i70 i70Var2 = new i70(i11, bArr2, unsignedShort3, i8);
                    mapArr[i].put(j70Var.name, i70Var2);
                    if (TAG_DNG_VERSION.equals(j70Var.name)) {
                        this.d = 3;
                    }
                    if (!TAG_MAKE.equals(j70Var.name)) {
                    }
                    this.d = 8;
                    if (l70Var.mPosition != j2) {
                        l70Var.c(j2);
                    }
                }
            }
            s3 = (short) (s + 1);
            s2 = s4;
            z3 = z3;
        }
        boolean z4 = z3;
        int i12 = l70Var.readInt();
        if (z4) {
            Log.d("ExifInterface", String.format("nextIfdOffset: %d", Integer.valueOf(i12)));
        }
        long j5 = i12;
        if (j5 <= 0) {
            if (z4) {
                Log.d("ExifInterface", "Stop reading file since a wrong offset may cause an infinite loop: " + i12);
                return;
            }
            return;
        }
        if (hashSet.contains(Integer.valueOf(i12))) {
            if (z4) {
                Log.d("ExifInterface", "Stop reading file since re-reading an IFD may cause an infinite loop: " + i12);
                return;
            }
            return;
        }
        l70Var.c(j5);
        if (mapArr[4].isEmpty()) {
            z(l70Var, 4);
        } else if (mapArr[5].isEmpty()) {
            z(l70Var, 5);
        }
    }

    public ExifInterface(String str) throws Throwable {
        j70[][] j70VarArr = Y;
        this.f = new HashMap[j70VarArr.length];
        this.g = new HashSet(j70VarArr.length);
        this.h = ByteOrder.BIG_ENDIAN;
        if (str != null) {
            q(str);
        } else {
            cs.h("filename cannot be null");
            throw null;
        }
    }

    public ExifInterface(FileDescriptor fileDescriptor) throws Throwable {
        boolean z2;
        j70[][] j70VarArr = Y;
        this.f = new HashMap[j70VarArr.length];
        this.g = new HashSet(j70VarArr.length);
        this.h = ByteOrder.BIG_ENDIAN;
        FileInputStream fileInputStream = null;
        if (fileDescriptor != null) {
            this.c = null;
            this.a = null;
            if (r(fileDescriptor)) {
                this.b = fileDescriptor;
                try {
                    fileDescriptor = Os.dup(fileDescriptor);
                    z2 = true;
                } catch (Exception e) {
                    throw new IOException("Failed to duplicate file descriptor", e);
                }
            } else {
                this.b = null;
                z2 = false;
            }
            try {
                FileInputStream fileInputStream2 = new FileInputStream(fileDescriptor);
                try {
                    t(fileInputStream2);
                    b43.g(fileInputStream2);
                    if (z2) {
                        b43.f(fileDescriptor);
                    }
                } catch (Throwable th) {
                    th = th;
                    fileInputStream = fileInputStream2;
                    b43.g(fileInputStream);
                    if (z2) {
                        b43.f(fileDescriptor);
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
            }
        } else {
            cs.h("fileDescriptor cannot be null");
            throw null;
        }
    }

    @Deprecated
    public boolean getLatLong(float[] fArr) {
        double[] latLong = getLatLong();
        if (latLong == null) {
            return false;
        }
        fArr[0] = (float) latLong[0];
        fArr[1] = (float) latLong[1];
        return true;
    }

    public ExifInterface(InputStream inputStream) {
        this(inputStream, 0);
    }

    public ExifInterface(File file) throws Throwable {
        j70[][] j70VarArr = Y;
        this.f = new HashMap[j70VarArr.length];
        this.g = new HashSet(j70VarArr.length);
        this.h = ByteOrder.BIG_ENDIAN;
        if (file != null) {
            q(file.getAbsolutePath());
        } else {
            cs.h("file cannot be null");
            throw null;
        }
    }
}
